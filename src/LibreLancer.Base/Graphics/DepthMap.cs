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

using System.Numerics;
using LibreLancer.Graphics.Backends;

namespace LibreLancer.Graphics
{
	public class DepthMap : Texture2D
    {
        internal IDepthMap DepthBacking;
		public DepthMap(RenderContext context, int width, int height)
        {
            DepthBacking = context.Backend.CreateDepthMap(width, height);
            SetBacking2D(DepthBacking);
        }

        public void BindFramebuffer() => DepthBacking.BindFramebuffer();
        public override void Dispose() => DepthBacking.Dispose();
    }
}
