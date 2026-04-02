using System.Collections.Generic;
using System.Linq;

public class SimulationManager
{
    private List<BaseEntity> _entities = new List<BaseEntity>();

    public void AddEntity(BaseEntity entity) => _entities.Add(entity);

    public void ProcessEcologicalBalance()
    {
        var criticalEntities = _entities.Where(e => e.HealthPoints < 20).ToList();

        foreach (var entity in criticalEntities)
        {
            entity.Heal(10.0f);
        }
    }

    public void Tick()
    {
        foreach (var entity in _entities)
        {
            entity.UpdateState();
        }
    }
}
