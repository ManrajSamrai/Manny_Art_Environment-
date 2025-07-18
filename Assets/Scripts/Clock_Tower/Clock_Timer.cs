using System;
using LostRealms.Level;
using UnityEngine;

public class Clock_Timer : MonoBehaviour
{
    [Serializable]
    public record Target
    {
        [Tooltip("The switch target to trigger after the clock times out.")] public Switchable_Base SwitchTarget;
        [Tooltip("The number values to pass to the switch target, such as the path ID if switching a platform's path. The clock will go through these each time it times out. A value of -1 disables the switch target, anything else enables it.")]
        public int[] ValuesToPass;

        public int CurrentIndex;
    }
    
    [Tooltip("The rate (in seconds) at which the clock 'ticks'. Values <=0 will disable the tower.")] public double TickRate;
    [Tooltip("The targets that the clock should switch.")] public Target[] Targets;

    [Tooltip("Material for visualising when the tower ticks down. To be removed later.")]
    public Material Material;
    
    public double _ticksLeft;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _ticksLeft = TickRate;

        Tick(); // tick once to set everything up
    }

    // Update is called once per frame
    void Update()
    {
        if (TickRate <= 0) return;

        var prevTickCount = _ticksLeft;
        
        _ticksLeft -= Time.deltaTime;

        // if we've just hit a new second
        if (Math.Ceiling(_ticksLeft) < Math.Ceiling(prevTickCount))
        {
            Material.color = Math.Ceiling(_ticksLeft) % 2 == 0 ? Color.red : Color.green;
        }
        
        if (_ticksLeft > 0) return;

        Tick();
        
        _ticksLeft = TickRate;
        Material.color = Color.blue;
    }

    void Tick()
    {
        foreach (var target in Targets)
        {
            var value = target.ValuesToPass[target.CurrentIndex++];

            if (target.CurrentIndex > target.ValuesToPass.Length - 1)
            {
                target.CurrentIndex = 0;
            }
            
            target.SwitchTarget.Switch(this, value, value != -1);
        }
    }
}
