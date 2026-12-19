using Domain.Enums;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using HorseSex = Domain.Enums.HorseSex;

namespace Application.HorseApp.InfoGeneration
{
    public class RandomHorseName
    {
        private static readonly Random rnd = new();
        public async Task<string> HorseNameRandomizer(string sex)
        {

            switch (sex)
            {
                case "Mare":

                    Array mareValues = Enum.GetValues(typeof(HorseMareNames));

                    var horseMareName =
                        (HorseMareNames)mareValues.GetValue(
                            rnd.Next(mareValues.Length));

                    return horseMareName.ToString();

                case "Stallion":

                    Array stallionValues = Enum.GetValues(typeof(HorseStallionNames));

                    var horseStallionName =
                        (HorseStallionNames)stallionValues.GetValue(
                            rnd.Next(stallionValues.Length));

                    return horseStallionName.ToString();

                default:
                    return "Unknown";
            }
        }
    }
}
