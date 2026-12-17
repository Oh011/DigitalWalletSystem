using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal
{
    public class UserDto
    {

        public long Id { get; set; }    

        public string UserName { get; set; }

        public string Email { get; set; }   


        public string Role { get; set; }


        public string AccountStatus { get; set; }
    }
}
