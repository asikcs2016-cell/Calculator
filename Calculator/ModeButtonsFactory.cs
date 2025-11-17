using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class ModeButtonsFactory
    {
        public static BaseModeButtons Create(ModeCalulator mode, ButtonHandler buttonHandler)
        {
            switch (mode)
            {
                case ModeCalulator.Default:
                    return new DefaultModeButtons(buttonHandler);

                case ModeCalulator.Engineering:
                    return new EngineeringModeButtons(buttonHandler);

                default:
                    throw new ArgumentException("Нету такого режима");
            }
        }
    }
}
