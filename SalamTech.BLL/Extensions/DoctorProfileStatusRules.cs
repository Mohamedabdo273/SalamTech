using SalamTech.Core.Entities;
using System.Collections.Generic;
using System.Linq;

namespace SalamTech.BLL.Extensions
{
    /// <summary>
    /// The single rule that moves Doctor.ProfileStatus to "completed" (4):
    /// every non-CS legal document type has at least RequiredImages documents uploaded.
    /// It depends only on the doctor's documents, not on who uploaded them or on Doctor.StatusId.
    /// </summary>
    public static class DoctorProfileStatusRules
    {
        public const int CompletedProfileStatus = 4;

        /// <param name="doctor">Tracked doctor entity; the caller commits.</param>
        /// <param name="legalDocumentTypes">Legal document types; CS types are ignored.</param>
        /// <param name="doctorDocuments">All of this doctor's documents, including any not saved yet.</param>
        public static void CompleteIfDocumentsUploaded(Doctor doctor,
            IEnumerable<LegalDocumentType> legalDocumentTypes,
            IEnumerable<DoctorDocument> doctorDocuments)
        {
            if (doctor.ProfileStatus >= CompletedProfileStatus)
                return;

            var uploadedPerType = doctorDocuments
                .GroupBy(d => d.LegalDocumentTypeId)
                .ToDictionary(g => g.Key, g => g.Count());

            var allUploaded = legalDocumentTypes
                .Where(t => !t.Csdocumnet)
                .All(t => (uploadedPerType.TryGetValue(t.Id, out var count) ? count : 0) >= (t.RequiredImages ?? 1));

            if (allUploaded)
                doctor.ProfileStatus = CompletedProfileStatus;
        }
    }
}
