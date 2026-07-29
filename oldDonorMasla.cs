using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationMGS
{
    public class oldDonorMasla
    {
        public int DonorID { get; set; }
        public string Name { get; set; }
        public string BloodGroup { get; set; }
        public override string ToString()
        {
            return Name + " (" + BloodGroup + ")";
        }
    }
}
