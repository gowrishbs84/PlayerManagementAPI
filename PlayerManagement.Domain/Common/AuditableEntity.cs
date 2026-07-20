using System;
using System.Collections.Generic;
using System.Text;

namespace PlayerManagement.Domain.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime CreatedDt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDt { get; set; }

        public string? ModifiedBy { get; set; }

        public uint RowVersion { get; set; }

        public string? InstanceId { get; set; }
    }
}
