namespace weaponStatsClass
{
    abstract class Weapon
    {
        public abstract string Name { get; set; }
        public abstract string Class { get; set; }
        public abstract int Damage { get; set; }
        public abstract double sellPrice { get; set; }
        public abstract string printStats();
    }
    class Blade : Weapon
    {
        public override string Name { get; set; }
        public override string Class { get; set; }
        public string Specification { get; set; }
        public override int Damage { get; set; }
        public override double sellPrice { get; set; }

        public Blade()
        {
            Name = "";
            Class = "Blade";
            Specification = "";
            Damage = 0;
            sellPrice = 0;
        }
        public Blade(string Name, string Specification, int Damage, double sellPrice)
        {
            this.Name = Name;
            Class = "Blade";
            this.Specification = Specification;
            this.Damage = Damage;
            this.sellPrice = sellPrice;
        }
        public override string printStats()
        {
            return ($"==={Name} Stats===\nName: {Name}\nWeapon Class: {Class}\nSpecification: {Specification}\nDamage: {Damage} hitpoints\nSell Price: {sellPrice} dabloons\n");
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Blade item1 = new Blade();
            item1.Name = "Excalibur";
            item1.Specification = "Longsword";
            item1.Damage = 215;
            item1.sellPrice = 1136;
            Console.WriteLine(item1.printStats());

            Blade item2 = new Blade("Corrupted Dagger", "Dagger", 111, 640);
            Console.WriteLine(item2.printStats());
        }
    }
}
