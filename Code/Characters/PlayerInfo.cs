
using Sandbox;
using System;

public sealed class PlayerInfo : Component{
  [Property] public float Health {get;set;} = 100f;

  [Property] public float MaxHealth {get;set;} = 100f;

  [Property] public float Armor {get;set;} = 0f;
  [Property] public float MaxArmor {get;set;} = 100f;

  [Property] public int coins {get;set;} = 0;

  [Property] public int ActiveSlot {get;set;} = 0;
  [Property] public int Slots {get;set;} = 9;

  protected override void OnUpdate()
	{
    base.OnUpdate();
    // Only the local player should handle input
    if (IsProxy)
        return;

    float wheel = Input.MouseWheel.y;

    if (wheel != 0)
    {
      int direction = Math.Sign(wheel);
      ActiveSlot = (ActiveSlot + direction + Slots) % Slots;   // +Slots fixes negative wrap
    }
  }
}