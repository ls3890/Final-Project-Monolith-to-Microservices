namespace projact.models
{
    public class Gift
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int DonatorId { get; set; }
        //קשר בין מתנה לתורם, כל מתנה שייכת לתורם אחד, אבל לתורם יכולות להיות מתנות רבות
        public Donator Donator { get; set; }
        
        public decimal Price { get; set; }
        //
        public int NumOfCustomers { get; set; } 
        
        public string Category { get; set; }
        
        public int? WinnerId { get; set; }
        //קשר בין מתנה למנצח, כל מתנה יכולה להיות שייכת למנצח אחד, אבל מנצח יכול לזכות במתנות רבות
        public User Winner { get; set; }
        //רשימת רכישות של המתנה זו
        public List<Purchases> Purchases { get; set; } = new List<Purchases>();
        
        public int NumOfCostermes { get; internal set; }
    }
}
