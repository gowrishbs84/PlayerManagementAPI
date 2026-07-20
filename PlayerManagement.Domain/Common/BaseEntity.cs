using System;
using System.Collections.Generic;
using System.Text;

namespace PlayerManagement.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { protected set; get; } = Guid.NewGuid();    
    }
}
