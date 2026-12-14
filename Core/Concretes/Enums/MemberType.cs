using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.Enums
{
    public enum MemberType
    {
        [Display(Name = "Yönetici")]
        Admin,
        [Display(Name = "Müşteri")]
        Customer,
        [Display(Name = "Mağaza")]
        StoreOwner
    }
}
