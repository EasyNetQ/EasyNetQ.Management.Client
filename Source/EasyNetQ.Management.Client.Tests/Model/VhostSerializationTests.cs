using EasyNetQ.Management.Client.Model;

namespace EasyNetQ.Management.Client.Tests.Model;

public class VhostSerializationTests
{
    private readonly IReadOnlyList<Vhost> vhosts =
        ResourceLoader.LoadObjectFromJson<IReadOnlyList<Vhost>>("Vhosts.json", ManagementClient.SerializerOptions);

    [Fact]
    public void Should_deserialize_the_settings()
    {
        var shop = vhosts[0];

        shop.Name.Should().Be("shop");
        shop.Description.Should().Be("Orders and payments");
        shop.Tags.Should().Equal("production", "eu");
        shop.DefaultQueueType.Should().Be("quorum");
        shop.ProtectedFromDeletion.Should().BeTrue();
        shop.ClusterState.Should().Equal(new Dictionary<string, string> { ["rabbit@localhost"] = "running" });
    }

    [Fact]
    public void Should_deserialize_the_counts_and_their_samples()
    {
        var shop = vhosts[0];

        (shop.Messages, shop.MessagesReady, shop.MessagesUnacknowledged).Should().Be((4, 3, 1));
        shop.MessagesDetails!.Samples!.Select(s => s.Sample).Should().Equal(4, 3);
        shop.MessagesDetails.Samples![0].Timestamp.Should().Be(DateTimeOffset.FromUnixTimeMilliseconds(1797422400000).UtcDateTime);
        shop.MessageStats!.Publish.Should().Be(9);
        shop.MessageStats.PublishDetails!.Samples!.Select(s => s.Sample).Should().Equal(9, 8);
        (shop.MessageStats.GetEmpty, shop.MessageStats.DropUnroutable, shop.MessageStats.ReturnUnroutable).Should().Be((2, 1, 0));
    }

    [Fact]
    public void Should_keep_an_undefined_default_queue_type_and_default_what_is_missing()
    {
        var root = vhosts[1];

        root.DefaultQueueType.Should().Be("undefined");
        root.ProtectedFromDeletion.Should().BeFalse();
        root.Messages.Should().Be(0);
        root.MessagesDetails.Should().BeNull();
        root.MessageStats.Should().BeNull();
    }
}
