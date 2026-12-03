namespace Diligent;

[System.Flags]
public enum _COLOR_MASK
{
    COLOR_MASK_NONE = ((int)(0U)),
    COLOR_MASK_RED = ((int)(1U << 0)),
    COLOR_MASK_GREEN = ((int)(1U << 1)),
    COLOR_MASK_BLUE = ((int)(1U << 2)),
    COLOR_MASK_ALPHA = ((int)(1U << 3)),
    COLOR_MASK_RGB = COLOR_MASK_RED | COLOR_MASK_GREEN | COLOR_MASK_BLUE,
    COLOR_MASK_ALL = (COLOR_MASK_RGB | COLOR_MASK_ALPHA),
}
