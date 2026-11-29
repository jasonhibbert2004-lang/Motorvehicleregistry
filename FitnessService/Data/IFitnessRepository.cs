using FitnessService.Models;

namespace FitnessService.Data;

/// <summary>Data access for fitness certificates (kept separate from the controller).</summary>
public interface IFitnessRepository
{
    /// <summary>
    /// Finds the vehicle by chassis number and returns its latest certificate,
    /// or null if the vehicle has no fitness record.
    /// </summary>
    Task<CertificateRecord?> GetLatestCertificateAsync(string chassis);
}
