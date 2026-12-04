/*
 * Author: Nikolay Dvurechensky and Librelancer Contributors
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 04 декабря 2026 06:52:22
 * Version: 1.0.2678
 */

// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using LibreLancer.Data.Ini;

namespace LibreLancer.Data.Universe
{
    [ParsedSection]
    public partial class NebulaDynamicLightning
    {
        [Entry("gap")]
        public float Gap;
        [Entry("duration")]
        public float Duration;
        [Entry("color")]
        public Color4 Color;
        [Entry("ambient_intensity")]
        public float AmbientIntensity;
        [Entry("intensity_increase")]
        public float IntensityIncrease;
    }
}
