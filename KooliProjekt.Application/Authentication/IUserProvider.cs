using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Authentication
{
    public interface IUserProvider
    {
        int? GetUserId();
    }
}
