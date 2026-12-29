namespace Gora.Web.Components.Shared;

/// <param name="Photo">The N in wwwroot/images/gallery-N.jpg.</param>
public sealed record Work(int Photo, string Title, string Event, string Colors, string Features);

/// <summary>Details shown when a photo is opened. Written from what is visible in each photo.</summary>
public static class PortfolioData
{
    public static readonly Work[] All =
    [
        new(1, "Casino night", "Themed party", "Black, silver and blue light", "Playing cards, poker chips, money bags"),
        new(2, "Race cars", "Themed celebration", "Red and black", "Balloon arch, road, tire and stop sign props, chair"),
        new(3, "Safari jungle", "Themed celebration", "Green, brown and white", "Animal cutouts, leaves, chair, bendable lights"),
        new(4, "Pastel blooms", "Birthday", "Pink, purple and white", "Balloon garland with flowers, standee letter box"),
        new(5, "Groovy daisies", "Birthday", "Pastel pink, yellow and teal", "Daisy balloons, van cutout, bendable lights, par light"),
        new(6, "Little boss", "Christening", "Light blue, black and peach", "Photo panel, balloon garland"),
        new(7, "Hot air balloon baptism", "Christening", "Blue and white", "Balloon columns, teddy bear, chair, name blocks"),
        new(8, "Up in the clouds", "Themed celebration", "Light blue and white", "Hot air balloon cutouts, bendable lights, par light"),
        new(9, "Teddy in the sky", "Dedication", "Blue and white", "Teddy bear, hot air balloons, hanging lights"),
        new(10, "Dusty rose", "Celebration", "Rose, mauve and silver", "Arched panel, balloon garland with flowers"),
        new(11, "Company Christmas party", "Corporate", "Red, green and gold", "Candy canes, peppermints, Santa balloon, fairy lights"),
        new(12, "Teddy bear table", "Themed celebration", "Brown, cream and white", "Teddy bears, high chair, bendable lights"),
        new(13, "Building blocks", "Birthday", "Red and blue", "Balloon arch, block-style number"),
        new(14, "Baby bear blues", "Christening", "Light blue, grey and white", "Teddy bear balloon, covered chair"),
        new(15, "Black and blush", "Birthday", "Black and pink", "Arched panel, organic balloon garland, par light"),
        new(16, "Golden glow", "Birthday", "Gold, cream and rose gold", "Chrome balloon garland, name lettering, chair"),
        new(17, "Pink and pearl", "Birthday", "Pink, cream and gold", "Ribbon accents, bendable lights, par light"),
        new(18, "Pink ribbon", "Christening", "Pink, red and white", "Balloon arch, giant ribbon panel, pillar, par light"),
        new(19, "Unicorn dreams", "Birthday and baptism", "Pink and purple", "Unicorn cutouts, photo standee"),
        new(20, "Checkered flag", "Birthday", "Red and black", "Checkered balloons, tire and road props, chair, bendable lights"),
        new(21, "Garden bunny", "Birthday", "Red and pink", "Character cutouts, flower accents"),
        new(22, "White and gold", "Celebration", "White and gold with bright accents", "Draped backdrop, block-style pillar"),
        new(23, "Royal blue skies", "Themed celebration", "Royal blue and white", "Balloon arch, hot air balloon, par light"),
        new(24, "Navy and gold", "Birthday", "Navy and gold", "Starburst balloons, arched panel, par light"),
        new(25, "Silver sparkle", "Birthday", "Black, silver and white", "Sequin panel, starburst balloons, black drape")
    ];
}
