using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Shared.Parameters
{



    public class PaginationQueryParameters
    {
        private const int MaxPageSize = 10;

        private int _pageSize = MaxPageSize;

        public int PageIndex { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value switch
            {
                <= 0 => 1,
                > MaxPageSize => MaxPageSize,
                _ => value
            };
        }
    }
}
