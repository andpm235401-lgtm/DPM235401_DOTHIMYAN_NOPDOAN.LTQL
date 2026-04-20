using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NguoiDung_DTO
    {
        private string maND;
        private string hoND;
        private string tenND;
        private string maChucVu;

        public string MaND { get => maND; set => maND = value; }
        public string HoND { get => hoND; set => hoND = value; }
        public string TenND { get => tenND; set => tenND = value; }
        public string MaChucVu { get => maChucVu; set => maChucVu = value; }
    }
}
