using Moq;
using Xunit;
using System;
using System.Collections.Generic;

namespace ZKT.Tests;

public class FingerprintReaderTests
{
    private readonly Mock<IZKEM> _mockZkem;
    private readonly FingerprintReader _fingerprintReader;

    public FingerprintReaderTests()
    {
        _mockZkem = new Mock<IZKEM>();
        _fingerprintReader = new FingerprintReader(_mockZkem.Object);
    }

    [Fact]
    public void ConnectToDevice_ShouldReturnTrue_WhenConnectionIsSuccessful()
    {
        // Arrange
        _mockZkem.Setup(x => x.Connect_Net("192.168.1.201", 4370)).Returns(true);

        // Act
        var result = _fingerprintReader.ConnectToDevice("192.168.1.201", 4370);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void ConnectToDevice_ShouldReturnFalse_WhenConnectionFails()
    {
        // Arrange
        _mockZkem.Setup(x => x.Connect_Net("192.168.1.201", 4370)).Returns(false);

        // Act
        var result = _fingerprintReader.ConnectToDevice("192.168.1.201", 4370);

        // Assert
        Assert.False(result);
    }

    public delegate bool GetGeneralLogDataDelegate(int machineNumber, ref string enrollNumber, ref int verifyMode, ref int inOutMode, ref int year, ref int month, ref int day, ref int hour, ref int minute, ref int second, ref int workCode);

    [Fact]
    public void FetchLogs_ShouldReturnLogs_WhenLogsAreAvailable()
    {
        // Arrange
        int machineNumber = 1;
        _mockZkem.Setup(x => x.ReadAllGLogData(machineNumber)).Returns(true);

        int callCount = 0;
        _mockZkem.Setup(x => x.SSR_GetGeneralLogData(
            machineNumber,
            ref It.Ref<string>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny))
            .Returns(new GetGeneralLogDataDelegate((int mn, ref string en, ref int vm, ref int iom, ref int y, ref int m, ref int d, ref int h, ref int min, ref int s, ref int wc) =>
            {
                callCount++;
                if (callCount == 1)
                {
                    en = "101"; vm = 1; iom = 0; y = 2023; m = 10; d = 27; h = 10; min = 30; s = 0; wc = 0;
                    return true;
                }
                if (callCount == 2)
                {
                    en = "102"; vm = 1; iom = 0; y = 2023; m = 10; d = 27; h = 10; min = 31; s = 0; wc = 0;
                    return true;
                }
                return false;
            }));

        // Act
        var logs = _fingerprintReader.FetchLogs(machineNumber);

        // Assert
        Assert.Equal(2, logs.Count);
        Assert.Equal(101u, logs[0].EnrollNumber);
        Assert.Equal(102u, logs[1].EnrollNumber);
        Assert.Equal(new DateTime(2023, 10, 27, 10, 30, 0), logs[0].LogTime);
    }

    [Fact]
    public void FetchLogs_ShouldThrowException_WhenReadAllGLogDataFails()
    {
        // Arrange
        int machineNumber = 1;
        _mockZkem.Setup(x => x.ReadAllGLogData(machineNumber)).Returns(false);

        // Act & Assert
        var exception = Assert.Throws<Exception>(() => _fingerprintReader.FetchLogs(machineNumber));
        Assert.Equal("Failed to read logs from the device.", exception.Message);
    }

    [Fact]
    public void FetchLogs_ShouldReturnEmptyList_WhenNoLogsAreFound()
    {
        // Arrange
        int machineNumber = 1;
        _mockZkem.Setup(x => x.ReadAllGLogData(machineNumber)).Returns(true);
        _mockZkem.Setup(x => x.SSR_GetGeneralLogData(
            machineNumber,
            ref It.Ref<string>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny,
            ref It.Ref<int>.IsAny)).Returns(false);

        // Act
        var logs = _fingerprintReader.FetchLogs(machineNumber);

        // Assert
        Assert.Empty(logs);
    }
}
