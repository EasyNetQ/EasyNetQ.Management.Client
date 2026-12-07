using System.Text.Json;
using EasyNetQ.Management.Client.Model;

namespace EasyNetQ.Management.Client.Tests.Model;

public class ShovelStatusSerializationTests
{
    private const string Common = """
        "name":"s1","vhost":"/","node":"rabbit@host","timestamp":"2026-12-07 22:28:24","type":"dynamic","state":"running"
        """;

    [Fact]
    public void Should_deserialize_progress_fields_with_unlimited_remaining()
    {
        var json = "{" + Common + ""","pending":0,"remaining":"unlimited","remaining_unacked":"unlimited","forwarded":3}""";

        var status = JsonSerializer.Deserialize<ShovelStatus>(json, ManagementClient.SerializerOptions)!;

        status.Pending.Should().Be(0);
        status.Remaining.Should().Be("unlimited");
        status.RemainingUnacked.Should().Be("unlimited");
        status.Forwarded.Should().Be(3);
        status.JsonExtensionData.Should().BeNull();
    }

    [Fact]
    public void Should_deserialize_numeric_remaining_as_string()
    {
        var json = "{" + Common + ""","pending":1,"remaining":10,"remaining_unacked":7,"forwarded":0}""";

        var status = JsonSerializer.Deserialize<ShovelStatus>(json, ManagementClient.SerializerOptions)!;

        status.Remaining.Should().Be("10");
        status.RemainingUnacked.Should().Be("7");
    }

    [Fact]
    public void Should_deserialize_status_without_progress_fields()
    {
        var json = "{" + Common + "}";

        var status = JsonSerializer.Deserialize<ShovelStatus>(json, ManagementClient.SerializerOptions)!;

        status.Pending.Should().BeNull();
        status.Remaining.Should().BeNull();
        status.RemainingUnacked.Should().BeNull();
        status.Forwarded.Should().BeNull();
    }
}
