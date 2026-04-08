using ConstructionBot.Application.Workers.Commands;
using ConstructionBot.Application.Workers.Queries;
using ConstructionBot.Domain.Enums;
using ConstructionBot.Infrastructure.Telegram.States;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ConstructionBot.Infrastructure.Telegram.Handlers;

public class UpdateHandler
{
    private readonly ITelegramBotClient _botClient;
    private readonly IMediator _mediator;
    private readonly IMemoryCache _cache;

    public UpdateHandler(ITelegramBotClient botClient, IMediator mediator, IMemoryCache cache)
    {
        _botClient = botClient;
        _mediator = mediator;
        _cache = cache;
    }

    public async Task HandleUpdateAsync(Update update)
    {
        if (update.Message is { } message)
        {
            await HandleMessageAsync(message);
        }
        else if (update.CallbackQuery is { } callbackQuery)
        {
            await HandleCallbackQueryAsync(callbackQuery);
        }
    }

    private async Task HandleMessageAsync(Message message)
    {
        var chatId = message.Chat.Id;
        var text = message.Text;

        var state = _cache.GetOrCreate(chatId, entry => new UserState());

        if (text == "/start" || text == "Main Menu")
        {
            state.State = RegistrationState.None;
            await ShowMainMenu(chatId);
            return;
        }

        switch (state.State)
        {
            case RegistrationState.None:
                await HandleMainMenuSelection(message, state);
                break;
            case RegistrationState.AwaitingName:
                state.FullName = text;
                state.State = RegistrationState.AwaitingPhone;
                await _botClient.SendMessage(chatId, "Please send your phone number (e.g. +1234567890):");
                break;
            case RegistrationState.AwaitingPhone:
                state.Phone = text;
                state.State = RegistrationState.AwaitingServiceType;
                var markup = new InlineKeyboardMarkup(new[]
                {
                    new[] { InlineKeyboardButton.WithCallbackData("Finishing", "svc_1"), InlineKeyboardButton.WithCallbackData("Roofing", "svc_2") }
                });
                await _botClient.SendMessage(chatId, "Select your service type:", replyMarkup: markup);
                break;
            case RegistrationState.AwaitingDescription:
                state.Description = text;
                state.State = RegistrationState.AwaitingPhotos;
                await _botClient.SendMessage(chatId, "Please send 1-5 photos of your work. Send /done when finished.");
                break;
            case RegistrationState.AwaitingPhotos:
                if (text == "/done")
                {
                    await RegisterWorker(chatId, state);
                }
                else if (message.Photo != null)
                {
                    state.PhotoFileIds.Add(message.Photo.Last().FileId);
                    await _botClient.SendMessage(chatId, $"Received {state.PhotoFileIds.Count} photos. Send /done to complete.");
                }
                break;
        }
    }

    private async Task HandleMainMenuSelection(Message message, UserState state)
    {
        switch (message.Text)
        {
            case "Find Worker":
                var markup = new InlineKeyboardMarkup(new[]
                {
                    new[] { InlineKeyboardButton.WithCallbackData("Finishing", "search_1"), InlineKeyboardButton.WithCallbackData("Roofing", "search_2") }
                });
                await _botClient.SendMessage(message.Chat.Id, "What kind of worker do you need?", replyMarkup: markup);
                break;
            case "I am a Worker":
                state.State = RegistrationState.AwaitingName;
                await _botClient.SendMessage(message.Chat.Id, "Let's register! What is your full name?");
                break;
            default:
                await ShowMainMenu(message.Chat.Id);
                break;
        }
    }

    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery)
    {
        var chatId = callbackQuery.Message!.Chat.Id;
        var data = callbackQuery.Data;
        var state = _cache.GetOrCreate(chatId, entry => new UserState());

        if (data.StartsWith("svc_"))
        {
            state.ServiceType = int.Parse(data.Split('_')[1]);
            state.State = RegistrationState.AwaitingDescription;
            await _botClient.SendMessage(chatId, "Describe your experience and services:");
            await _botClient.AnswerCallbackQuery(callbackQuery.Id);
        }
        else if (data.StartsWith("search_"))
        {
            var svcType = (ServiceType)int.Parse(data.Split('_')[1]);
            var workers = await _mediator.Send(new SearchWorkersQuery(svcType));

            if (!workers.Any())
            {
                await _botClient.SendMessage(chatId, "No workers found in this category.");
            }
            foreach (var worker in workers)
            {
                var profile = $"👷 *{EscapeMarkdown(worker.FullName)}*\n" +
                              $"📞 {EscapeMarkdown(worker.Phone)}\n" +
                              $"⭐ Rating: {worker.AverageRating:F1}\n" +
                              $"\n{EscapeMarkdown(worker.Description)}";

                if (worker.PhotoUrls.Any())
                {
                     // In real app we would use the URL from storage
                     await _botClient.SendMessage(chatId, profile + "\n[Photos view not fully implemented for mock storage]", parseMode: ParseMode.Markdown);
                }
                else
                {
                    await _botClient.SendMessage(chatId, profile, parseMode: ParseMode.Markdown);
                }
            }
            await _botClient.AnswerCallbackQuery(callbackQuery.Id);
        }
    }

    private string EscapeMarkdown(string text)
    {
        return text.Replace("_", "\\_").Replace("*", "\\*").Replace("[", "\\[").Replace("`", "\\`").Replace(".", "\\.");
    }

    private async Task ShowMainMenu(long chatId)
    {
        var keyboard = new ReplyKeyboardMarkup(new[]
        {
            new[] { new KeyboardButton("Find Worker"), new KeyboardButton("I am a Worker") },
            new[] { new KeyboardButton("Leave Review") }
        }) { ResizeKeyboard = true };

        await _botClient.SendMessage(chatId, "Welcome to Construction Worker Platform! How can I help you?", replyMarkup: keyboard);
    }

    private async Task RegisterWorker(long chatId, UserState state)
    {
        var photoStreams = new List<Stream>();
        foreach (var fileId in state.PhotoFileIds)
        {
            var stream = new MemoryStream();
            await _botClient.GetInfoAndDownloadFile(fileId, stream);
            stream.Position = 0;
            photoStreams.Add(stream);
        }

        var command = new RegisterWorkerCommand(
            chatId,
            state.FullName!,
            state.Phone!,
            state.ServiceType!.Value,
            state.Description!,
            photoStreams
        );

        try
        {
            await _mediator.Send(command);
            await _botClient.SendMessage(chatId, "Registration complete! Wait for admin approval.");
        }
        catch (InvalidOperationException ex)
        {
            await _botClient.SendMessage(chatId, $"Error: {ex.Message}");
        }
        finally
        {
            foreach (var stream in photoStreams) stream.Dispose();
        }

        state.State = RegistrationState.None;
        _cache.Remove(chatId);
    }
}
