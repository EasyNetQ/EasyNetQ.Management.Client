namespace EasyNetQ.Management.Client.Model;

/// <summary>
///     A virtual host. <see cref="DefaultQueueType"/> is as RabbitMQ returns it, <c>undefined</c> before 4.0 when none was set;
///     the details carry samples only when requested with <see cref="LengthsCriteria"/> and <see cref="RatesCriteria"/>.
/// </summary>
public record Vhost(
    string Name,
    bool Tracing = false,
    string? Description = null,
    IReadOnlyList<string>? Tags = null,
    string? DefaultQueueType = null,
    bool ProtectedFromDeletion = false,
    IReadOnlyDictionary<string, string>? ClusterState = null,
    long Messages = 0,
    long MessagesReady = 0,
    long MessagesUnacknowledged = 0,
    LengthsDetails? MessagesDetails = null,
    LengthsDetails? MessagesReadyDetails = null,
    LengthsDetails? MessagesUnacknowledgedDetails = null,
    MessageStats? MessageStats = null
);
