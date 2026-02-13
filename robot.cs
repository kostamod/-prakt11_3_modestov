using System;

namespace Robot_modestov
{
    public class robot
    {
        public int kollife;

        public int getlife()
        {
            return kollife;
        }

        public void Min(int a)
        {
            this.kollife = a / 2;
        }

        public void ApplyLogic(int startValue, robot[] others)
        {
            if (startValue <= 0) return;

            double diff = startValue - this.kollife;
            double percent = (diff / (double)startValue) * 100;

            if (percent >= 50)
            {
                foreach (var r in others) r.kollife += 30;
            }
            else if (percent >= 30)
            {
                foreach (var r in others) r.kollife += 20;
            }
        }
    }
}