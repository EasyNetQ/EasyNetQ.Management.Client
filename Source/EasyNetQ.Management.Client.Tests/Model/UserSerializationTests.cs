using System.Text.Json;
using EasyNetQ.Management.Client.Model;

namespace EasyNetQ.Management.Client.Tests.Model;

public class UserSerializationTests
{
    [Fact]
    public void Should_deserialize_user_with_password_hash()
    {
        const string json = """{"name":"bob","password_hash":"abc","hashing_algorithm":"rabbit_password_hashing_sha256","tags":["administrator"],"limits":{}}""";

        var user = JsonSerializer.Deserialize<User>(json, ManagementClient.SerializerOptions)!;

        user.Name.Should().Be("bob");
        user.PasswordHash.Should().Be("abc");
        user.HasPassword.Should().BeNull();
        user.Tags.Should().Equal("administrator");
    }

    [Fact]
    public void Should_deserialize_user_with_has_password()
    {
        const string json = """{"name":"bob","has_password":true,"hashing_algorithm":"rabbit_password_hashing_sha256","tags":["administrator"],"limits":{}}""";

        var user = JsonSerializer.Deserialize<User>(json, ManagementClient.SerializerOptions)!;

        user.Name.Should().Be("bob");
        user.PasswordHash.Should().BeNull();
        user.HasPassword.Should().BeTrue();
        user.Tags.Should().Equal("administrator");
    }

    [Fact]
    public void Should_deserialize_user_with_neither_password_hash_nor_has_password()
    {
        const string json = """{"name":"bob","tags":[]}""";

        var user = JsonSerializer.Deserialize<User>(json, ManagementClient.SerializerOptions)!;

        user.PasswordHash.Should().BeNull();
        user.HasPassword.Should().BeNull();
    }

    [Fact]
    public void Public_constructors_should_set_exactly_one_of_password_hash_and_has_password()
    {
        var withHash = new User("bob", "abc", Array.Empty<string>());
        var withFlag = new User("bob", true, Array.Empty<string>());

        withHash.PasswordHash.Should().Be("abc");
        withHash.HasPassword.Should().BeNull();
        withFlag.PasswordHash.Should().BeNull();
        withFlag.HasPassword.Should().BeTrue();
    }
}
