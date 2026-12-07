using System.Collections.Generic;
using KSerialization;
using UnityEngine;
using Effects = STRINGS.UI.BUILDINGEFFECTS;

namespace EmcHighTech
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class CabinetBattery : Battery, IGameObjectEffectDescriptor
    {
        [MyCmpReq]
        private KBatchedAnimController animationController = null;

        private bool flowAnimating;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            meter = new MeterController(
                animationController, "meter_target", "meter", Meter.Offset.Infront, Grid.SceneLayer.NoLayer);
            meter.SetPositionPercent(PercentFull);
            animationController.Play("off");
            UpdateFlowAnimation();
        }

        public override void EnergySim200ms(float dt)
        {
            base.EnergySim200ms(dt);
            UpdateFlowAnimation();
        }

        private void UpdateFlowAnimation()
        {
            bool shouldFlow = operational.IsOperational && JoulesAvailable > 0f;
            if (flowAnimating == shouldFlow)
            {
                return;
            }

            flowAnimating = shouldFlow;
            if (flowAnimating)
            {
                animationController.Play("working_loop", KAnim.PlayMode.Loop);
            }
            else
            {
                animationController.Play("off");
            }
        }

        List<Descriptor> IGameObjectEffectDescriptor.GetDescriptors(GameObject go)
        {
            string storedEnergy = GameUtil.GetFormattedJoules(capacity, "");
            string chargePower = GameUtil.GetFormattedWattage(chargeWattage);
            string outputPower = GameUtil.GetFormattedWattage(HighVoltageCabinetConfig.OutputWatts);

            return new List<Descriptor>
            {
                new Descriptor(
                    string.Format(Effects.BATTERYCAPACITY, storedEnergy),
                    string.Format(Effects.TOOLTIPS.BATTERYCAPACITY, storedEnergy)),
                new Descriptor($"最大充电功率 {chargePower}", "输入电路对储能柜充电时可提供的最大功率。"),
                new Descriptor(
                    string.Format(Effects.TRANSFORMER_OUTPUT_WIRE, outputPower),
                    Effects.TOOLTIPS.TRANSFORMER_OUTPUT_WIRE),
                new Descriptor(
                    Effects.TRANSFORMER_INPUT_WIRE, Effects.TOOLTIPS.TRANSFORMER_INPUT_WIRE,
                    Descriptor.DescriptorType.Requirement)
            };
        }
    }
}
