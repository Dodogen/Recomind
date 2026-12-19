namespace _Recomind.Scripts.Entities
{
    public interface IDamageable
    {
        void TakeDamage(float value, DamageSource damager);
    }

    public enum DamageSource
    {
        Player,       
        Enemy,        
        Boss,        
        Environment, 
        Fall,         
        Trap,     
        Projectile
    }
}