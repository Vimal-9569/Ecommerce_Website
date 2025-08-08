using System.ComponentModel.DataAnnotations;

namespace ECommersWebsite.Models
{
    public class Cart
    {
        [Key]
        public int cart_id { get; set; }
        public int cart_pid { get; set; }

        public int cart_quantity { get; set; }

        public int cart_cid { get; set; }
        public int cart_status { get; set; }

    }
}
