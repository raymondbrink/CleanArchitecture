#nullable enable
namespace NetActive.CleanArchitecture.Application.Mapping
{
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// Settings used by every <see cref="BaseMapper{TProfile}"/> when its mapper instance is created.
    /// </summary>
    /// <remarks>
    /// Mapper instances are created lazily on first access of <see cref="BaseMapper{TProfile}.Instance"/>,
    /// so configure these settings at application startup, before any mapper is used.
    /// </remarks>
    public static class BaseMapperSettings
    {
        /// <summary>
        /// Gets or sets the AutoMapper license key. See https://automapper.io for details.
        /// </summary>
        public static string? LicenseKey { get; set; }

        /// <summary>
        /// Gets or sets the logger factory passed to AutoMapper. Defaults to <see cref="NullLoggerFactory.Instance"/>.
        /// </summary>
        public static ILoggerFactory LoggerFactory { get; set; } = NullLoggerFactory.Instance;
    }
}
