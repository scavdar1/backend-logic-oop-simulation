public abstract class BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public float HealthPoints { get; protected set; }

    public abstract void UpdateState(); 

    public void Heal(float amount)
    {
        HealthPoints += amount;
        System.Console.WriteLine($"{Name} healed by {amount}. Current HP: {HealthPoints}");
    }
}
