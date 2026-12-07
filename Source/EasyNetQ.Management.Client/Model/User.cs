using EasyNetQ.Management.Client.Serialization;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace EasyNetQ.Management.Client.Model;

public record User
{
    // RabbitMQ < 4.4: /api/users returns password_hash
    public User(
        string Name,
        string PasswordHash,
        IReadOnlyList<string> Tags,
        HashAlgorithmName? HashingAlgorithm = null,
        Limits? Limits = null
    ) : this(Name, PasswordHash, null, Tags, HashingAlgorithm, Limits)
    {
    }

    // RabbitMQ 4.4+: /api/users returns has_password
    public User(
        string Name,
        bool HasPassword,
        IReadOnlyList<string> Tags,
        HashAlgorithmName? HashingAlgorithm = null,
        Limits? Limits = null
    ) : this(Name, null, HasPassword, Tags, HashingAlgorithm, Limits)
    {
    }

    // Used by System.Text.Json; tolerates either field, or neither
    [JsonConstructor]
    private User(
        string name,
        string? passwordHash,
        bool? hasPassword,
        IReadOnlyList<string> tags,
        HashAlgorithmName? hashingAlgorithm,
        Limits? limits
    )
    {
        Name = name;
        PasswordHash = passwordHash;
        HasPassword = hasPassword;
        Tags = tags;
        HashingAlgorithm = hashingAlgorithm;
        Limits = limits;
    }

    public string Name { get; init; }
    public string? PasswordHash { get; init; }
    public bool? HasPassword { get; init; }
    public IReadOnlyList<string> Tags { get; init; }

    [JsonConverter(typeof(HashAlgorithmNameConverter))]
    public HashAlgorithmName? HashingAlgorithm { get; init; }

    public Limits? Limits { get; init; }

    public void Deconstruct(
        out string name,
        out string? passwordHash,
        out IReadOnlyList<string> tags,
        out HashAlgorithmName? hashingAlgorithm,
        out Limits? limits
    )
    {
        name = Name;
        passwordHash = PasswordHash;
        tags = Tags;
        hashingAlgorithm = HashingAlgorithm;
        limits = Limits;
    }
}
