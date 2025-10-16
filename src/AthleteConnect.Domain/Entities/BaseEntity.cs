using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Entities
{
    namespace AthleteConnect.Domain.Common
    {
        public interface IEntityBase<TKey>
        {
            TKey Id { get; set; }
        }

        public interface IDeleteEntity
        {
            public DateTime? UpdatedDate { get; set; }
            public Guid UpdatedBy { get; set; }
            public string? IpAddress { get; set; }
            public bool IsDeleted { get; set; }
        }

        public interface IDeleteEntity<TKey> : IDeleteEntity, IEntityBase<TKey>
        {
        }

        public interface IAuditEntity
        {
            public DateTime CreatedDate { get; set; }
            public Guid CreatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }
            public Guid UpdatedBy { get; set; }

            public string? IpAddress { get; set; }
            public bool IsActive { get; set; }
        }
        public interface IAuditEntity<TKey> : IAuditEntity, IDeleteEntity<TKey>
        {
        }

        public abstract class BaseEntity<TKey> : IEntityBase<TKey>
        {
            [Key]
            //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public virtual TKey Id { get; set; } = default!;

        }

        public abstract class DeleteEntity<TKey> : BaseEntity<TKey>, IDeleteEntity<TKey>
        {
            public DateTime? UpdatedDate { get; set; }
            public Guid UpdatedBy { get; set; }
            public string? IpAddress { get; set; }
            public bool IsDeleted { get; set; }
        }

        public abstract class AuditEntity<TKey> : DeleteEntity<TKey>, IAuditEntity<TKey>
        {
            public DateTime CreatedDate { get; set; }
            public Guid CreatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }
            public Guid UpdatedBy { get; set; }
            public bool IsActive { get; set; }
            public string? IpAddress { get; set; }
        }
    }
}
