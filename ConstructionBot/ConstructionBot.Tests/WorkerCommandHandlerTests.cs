using ConstructionBot.Application.Workers.Commands;
using ConstructionBot.Domain.Entities;
using ConstructionBot.Domain.Interfaces;
using Moq;
using Xunit;

namespace ConstructionBot.Tests;

public class WorkerCommandHandlerTests
{
    private readonly Mock<IWorkerRepository> _workerRepositoryMock;
    private readonly Mock<IPhotoStorageService> _photoStorageServiceMock;

    public WorkerCommandHandlerTests()
    {
        _workerRepositoryMock = new Mock<IWorkerRepository>();
        _photoStorageServiceMock = new Mock<IPhotoStorageService>();
    }

    [Fact]
    public async Task Handle_RegisterWorkerCommand_ShouldAddWorker()
    {
        // Arrange
        var handler = new RegisterWorkerCommandHandler(_workerRepositoryMock.Object, _photoStorageServiceMock.Object);
        var command = new RegisterWorkerCommand(12345, "Test Worker", "+1234567890", 1, "Desc", new List<Stream> { new MemoryStream() });

        _photoStorageServiceMock.Setup(x => x.SavePhotoAsync(It.IsAny<Stream>(), It.IsAny<string>()))
            .ReturnsAsync("http://example.com/photo.jpg");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        _workerRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Worker>()), Times.Once);
        Assert.NotEqual(Guid.Empty, result);
    }
}
