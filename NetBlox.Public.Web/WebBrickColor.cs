using System.Numerics;

namespace NetBlox.Public.Web;

public record struct WebBrickColor
{
    public int Index;
    public string Name;
    public WebColor3 WebColor3;

    private static readonly Dictionary<int, WebBrickColor> AllColors = new Dictionary<int, WebBrickColor>()
    {
        [1] = new WebBrickColor(1, "White",		                new WebColor3(242, 243, 243)),
        [2] = new WebBrickColor(2, "Grey",		                    new WebColor3(161, 165, 162)),
        [3] = new WebBrickColor(3, "Light yellow",		            new WebColor3(249, 233, 153)),
        [5] = new WebBrickColor(5, "Brick yellow",		            new WebColor3(215, 197, 154)),
        [6] = new WebBrickColor(6, "Light green (Mint)",		    new WebColor3(194, 218, 184)),
        [9] = new WebBrickColor(9, "Light reddish violet",		    new WebColor3(232, 186, 200)),
        [11] = new WebBrickColor(11, "Pastel Blue",		        new WebColor3(128, 187, 219)),
        [12] = new WebBrickColor(12, "Light orange brown",		    new WebColor3(203, 132, 66)),
        [18] = new WebBrickColor(18, "Nougat",		                new WebColor3(204, 142, 105)),
        [21] = new WebBrickColor(21, "Bright red",		            new WebColor3(196, 40, 28)),
        [22] = new WebBrickColor(22, "Med. reddish violet",		new WebColor3(196, 112, 160)),
        [23] = new WebBrickColor(23, "Bright blue",		        new WebColor3(13, 105, 172)),
        [24] = new WebBrickColor(24, "Bright yellow",		        new WebColor3(245, 205, 48)),
        [25] = new WebBrickColor(25, "Earth orange",		        new WebColor3(98, 71, 50)),
        [26] = new WebBrickColor(26, "Black",		                new WebColor3(27, 42, 53)),
        [27] = new WebBrickColor(27, "Dark grey",		            new WebColor3(109, 110, 108)),
        [28] = new WebBrickColor(28, "Dark green",		            new WebColor3(40, 127, 71)),
        [29] = new WebBrickColor(29, "Medium green",		        new WebColor3(161, 196, 140)),
        [36] = new WebBrickColor(36, "Lig. Yellowich orange",		new WebColor3(243, 207, 155)),
        [37] = new WebBrickColor(37, "Bright green",		        new WebColor3(75, 151, 75)),
        [38] = new WebBrickColor(38, "Dark orange",		        new WebColor3(160, 95, 53)),
        [39] = new WebBrickColor(39, "Light bluish violet",		new WebColor3(193, 202, 222)),
        [40] = new WebBrickColor(40, "Transparent",		        new WebColor3(236, 236, 236)),
        [41] = new WebBrickColor(41, "Tr. Red",		            new WebColor3(205, 84, 75)),
        [42] = new WebBrickColor(42, "Tr. Lg blue",		        new WebColor3(193, 223, 240)),
        [43] = new WebBrickColor(43, "Tr. Blue",		            new WebColor3(123, 182, 232)),
        [44] = new WebBrickColor(44, "Tr. Yellow",		            new WebColor3(247, 241, 141)),
        [45] = new WebBrickColor(45, "Light blue",		            new WebColor3(180, 210, 228)),
        [47] = new WebBrickColor(47, "Tr. Flu. Reddish orange",	new WebColor3(217, 133, 108)),
        [48] = new WebBrickColor(48, "Tr. Green",		            new WebColor3(132, 182, 141)),
        [49] = new WebBrickColor(49, "Tr. Flu. Green",		        new WebColor3(248, 241, 132)),
        [50] = new WebBrickColor(50, "Phosph. White",		        new WebColor3(236, 232, 222)),
        [100] = new WebBrickColor(100, "Light red",		        new WebColor3(238, 196, 182)),
        [101] = new WebBrickColor(101, "Medium red",		        new WebColor3(218, 134, 122)),
        [102] = new WebBrickColor(102, "Medium blue",		        new WebColor3(110, 153, 202)),
        [103] = new WebBrickColor(103, "Light grey",		        new WebColor3(199, 193, 183)),
        [104] = new WebBrickColor(104, "Bright violet",		    new WebColor3(107, 50, 124)),
        [105] = new WebBrickColor(105, "Br. yellowish orange",		new WebColor3(226, 155, 64)),
        [106] = new WebBrickColor(106, "Bright orange",		    new WebColor3(218, 133, 65)),
        [107] = new WebBrickColor(107, "Bright bluish green",		new WebColor3(0, 143, 156)),
        [108] = new WebBrickColor(108, "Earth yellow",		        new WebColor3(104, 92, 67)),
        [110] = new WebBrickColor(110, "Bright bluish violet",		new WebColor3(67, 84, 147)),
        [111] = new WebBrickColor(111, "Tr. Brown",		        new WebColor3(191, 183, 177)),
        [112] = new WebBrickColor(112, "Medium bluish violet",		new WebColor3(104, 116, 172)),
        [113] = new WebBrickColor(113, "Tr. Medi. reddish violet",	new WebColor3(229, 173, 200)),
        [115] = new WebBrickColor(115, "Med. yellowish green",		new WebColor3(199, 210, 60)),
        [116] = new WebBrickColor(116, "Med. bluish green",		new WebColor3(85, 165, 175)),
        [118] = new WebBrickColor(118, "Light bluish green",		new WebColor3(183, 215, 213)),
        [119] = new WebBrickColor(119, "Br. yellowish green",		new WebColor3(164, 189, 71)),
        [120] = new WebBrickColor(120, "Lig. yellowish green",		new WebColor3(217, 228, 167)),
        [121] = new WebBrickColor(121, "Med. yellowish orange",	new WebColor3(231, 172, 88)),
        [123] = new WebBrickColor(123, "Br. reddish orange",		new WebColor3(211, 111, 76)),
        [124] = new WebBrickColor(124, "Bright reddish violet",	new WebColor3(146, 57, 120)),
        [125] = new WebBrickColor(125, "Light orange",		        new WebColor3(234, 184, 146)),
        [126] = new WebBrickColor(126, "Tr. Bright bluish violet",	new WebColor3(165, 165, 203)),
        [127] = new WebBrickColor(127, "Gold",		                new WebColor3(220, 188, 129)),
        [128] = new WebBrickColor(128, "Dark nougat",		        new WebColor3(174, 122, 89)),
        [131] = new WebBrickColor(131, "Silver",		            new WebColor3(156, 163, 168)),
        [133] = new WebBrickColor(133, "Neon orange",		        new WebColor3(213, 115, 61)),
        [134] = new WebBrickColor(134, "Neon green",		        new WebColor3(216, 221, 86)),
        [135] = new WebBrickColor(135, "Sand blue",		        new WebColor3(116, 134, 157)),
        [136] = new WebBrickColor(136, "Sand violet",		        new WebColor3(135, 124, 144)),
        [137] = new WebBrickColor(137, "Medium orange",	        new WebColor3(224, 152, 100)),
        [138] = new WebBrickColor(138, "Sand yellow",		        new WebColor3(149, 138, 115)),
        [140] = new WebBrickColor(140, "Earth blue",		        new WebColor3(32, 58, 86)),
        [141] = new WebBrickColor(141, "Earth green",		        new WebColor3(39, 70, 45)),
        [143] = new WebBrickColor(143, "Tr. Flu. Blue",		    new WebColor3(207, 226, 247)),
        [145] = new WebBrickColor(145, "Sand blue metallic",		new WebColor3(121, 136, 161)),
        [146] = new WebBrickColor(146, "Sand violet metallic",		new WebColor3(149, 142, 163)),
        [147] = new WebBrickColor(147, "Sand yellow metallic",		new WebColor3(147, 135, 103)),
        [148] = new WebBrickColor(148, "Dark grey metallic",		new WebColor3(87, 88, 87)),
        [149] = new WebBrickColor(149, "Black metallic",		    new WebColor3(22, 29, 50)),
        [150] = new WebBrickColor(150, "Light grey metallic",		new WebColor3(171, 173, 172)),
        [151] = new WebBrickColor(151, "Sand green",		        new WebColor3(120, 144, 130)),
        [153] = new WebBrickColor(153, "Sand red",		            new WebColor3(149, 121, 119)),
        [154] = new WebBrickColor(154, "Dark red",		            new WebColor3(123, 46, 47)),
        [157] = new WebBrickColor(157, "Tr. Flu. Yellow",		    new WebColor3(255, 246, 123)),
        [158] = new WebBrickColor(158, "Tr. Flu. Red",		        new WebColor3(225, 164, 194)),
        [168] = new WebBrickColor(168, "Gun metallic",		        new WebColor3(117, 108, 98)),
        [176] = new WebBrickColor(176, "Red flip/flop",		    new WebColor3(151, 105, 91)),
        [178] = new WebBrickColor(178, "Yellow flip/flop",		    new WebColor3(180, 132, 85)),
        [179] = new WebBrickColor(179, "Silver flip/flop",		    new WebColor3(137, 135, 136)),
        [180] = new WebBrickColor(180, "Curry",		            new WebColor3(215, 169, 75)),
        [190] = new WebBrickColor(190, "Fire Yellow",		        new WebColor3(249, 214, 46)),
        [191] = new WebBrickColor(191, "Flame yellowish orange",	new WebColor3(232, 171, 45)),
        [192] = new WebBrickColor(192, "Reddish brown",		    new WebColor3(105, 64, 40)),
        [193] = new WebBrickColor(193, "Flame reddish orange",		new WebColor3(207, 96, 36)),
        [194] = new WebBrickColor(194, "Medium stone grey",		new WebColor3(163, 162, 165)),
        [195] = new WebBrickColor(195, "Royal blue",		        new WebColor3(70, 103, 164)),
        [196] = new WebBrickColor(196, "Dark Royal blue",		    new WebColor3(35, 71, 139)),
        [198] = new WebBrickColor(198, "Bright reddish lilac",		new WebColor3(142, 66, 133)),
        [199] = new WebBrickColor(199, "Dark stone grey",		    new WebColor3(99, 95, 98)),
        [200] = new WebBrickColor(200, "Lemon metalic",		    new WebColor3(130, 138, 93)),
        [208] = new WebBrickColor(208, "Light stone grey",		    new WebColor3(229, 228, 223)),
        [209] = new WebBrickColor(209, "Dark Curry",		        new WebColor3(176, 142, 68)),
        [210] = new WebBrickColor(210, "Faded green",		        new WebColor3(112, 149, 120)),
        [211] = new WebBrickColor(211, "Turquoise",		        new WebColor3(121, 181, 181)),
        [212] = new WebBrickColor(212, "Light Royal blue",		    new WebColor3(159, 195, 233)),
        [213] = new WebBrickColor(213, "Medium Royal blue",		new WebColor3(108, 129, 183)),
        [216] = new WebBrickColor(216, "Rust",		                new WebColor3(144, 76, 42)),
        [217] = new WebBrickColor(217, "Brown",		            new WebColor3(124, 92, 70)),
        [218] = new WebBrickColor(218, "Reddish lilac",		    new WebColor3(150, 112, 159)),
        [219] = new WebBrickColor(219, "Lilac",		            new WebColor3(107, 98, 155)),
        [220] = new WebBrickColor(220, "Light lilac",		        new WebColor3(167, 169, 206)),
        [221] = new WebBrickColor(221, "Bright purple",	        new WebColor3(205, 98, 152)),
        [222] = new WebBrickColor(222, "Light purple",		        new WebColor3(228, 173, 200)),
        [223] = new WebBrickColor(223, "Light pink",		        new WebColor3(220, 144, 149)),
        [224] = new WebBrickColor(224, "Light brick yellow",		new WebColor3(240, 213, 160)),
        [225] = new WebBrickColor(225, "Warm yellowish orange",	new WebColor3(235, 184, 127)),
        [226] = new WebBrickColor(226, "Cool yellow",		        new WebColor3(253, 234, 141)),
        [232] = new WebBrickColor(232, "Dove blue",		        new WebColor3(125, 187, 221)),
        [268] = new WebBrickColor(268, "Medium lilac",		        new WebColor3(52, 43, 117)),
        [301] = new WebBrickColor(301, "Slime green",		        new WebColor3(80, 109, 84)),
        [302] = new WebBrickColor(302, "Smoky grey",		        new WebColor3(91, 93, 105)),
        [303] = new WebBrickColor(303, "Dark blue",		        new WebColor3(0, 16, 176)),
        [304] = new WebBrickColor(304, "Parsley green",	        new WebColor3(44, 101, 29)),
        [305] = new WebBrickColor(305, "Steel blue",		        new WebColor3(82, 124, 174)),
        [306] = new WebBrickColor(306, "Storm blue",		        new WebColor3(51, 88, 130)),
        [307] = new WebBrickColor(307, "Lapis",		            new WebColor3(16, 42, 220)),
        [308] = new WebBrickColor(308, "Dark indigo",	            new WebColor3(61, 21, 133)),
        [309] = new WebBrickColor(309, "Sea green",	            new WebColor3(52, 142, 64)),
        [310] = new WebBrickColor(310, "Shamrock",		            new WebColor3(91, 154, 76)),
        [311] = new WebBrickColor(311, "Fossil",		            new WebColor3(159, 161, 172)),
        [312] = new WebBrickColor(312, "Mulberry",		            new WebColor3(89, 34, 89)),
        [313] = new WebBrickColor(313, "Forest green",	            new WebColor3(31, 128, 29)),
        [314] = new WebBrickColor(314, "Cadet blue",	            new WebColor3(159, 173, 192)),
        [315] = new WebBrickColor(315, "Electric blue",		    new WebColor3(9, 137, 207)),
        [316] = new WebBrickColor(316, "Eggplant",		            new WebColor3(123, 0, 123)),
        [317] = new WebBrickColor(317, "Moss",		                new WebColor3(124, 156, 107)),
        [318] = new WebBrickColor(318, "Artichoke",		        new WebColor3(138, 171, 133)),
        [319] = new WebBrickColor(319, "Sage green",		        new WebColor3(185, 196, 177)),
        [320] = new WebBrickColor(320, "Ghost grey",		        new WebColor3(202, 203, 209)),
        [321] = new WebBrickColor(321, "Lilac",		            new WebColor3(167, 94, 155)),
        [322] = new WebBrickColor(322, "Plum",		                new WebColor3(123, 47, 123)),
        [323] = new WebBrickColor(323, "Olivine",		            new WebColor3(148, 190, 129)),
        [324] = new WebBrickColor(324, "Laurel green",		        new WebColor3(168, 189, 153)),
        [325] = new WebBrickColor(325, "Quill grey",		        new WebColor3(223, 223, 222)),
        [327] = new WebBrickColor(327, "Crimson",		            new WebColor3(151, 0, 0)),
        [328] = new WebBrickColor(328, "Mint",		                new WebColor3(177, 229, 166)),
        [329] = new WebBrickColor(329, "Baby blue",		        new WebColor3(152, 194, 219)),
        [330] = new WebBrickColor(330, "Carnation pink",	        new WebColor3(255, 152, 220)),
        [331] = new WebBrickColor(331, "Persimmon",		        new WebColor3(255, 89, 89)),
        [332] = new WebBrickColor(332, "Maroon",		            new WebColor3(117, 0, 0)),
        [333] = new WebBrickColor(333, "Gold",		                new WebColor3(239, 184, 56)),
        [334] = new WebBrickColor(334, "Daisy orange",	            new WebColor3(248, 217, 109)),
        [335] = new WebBrickColor(335, "Pearl",		            new WebColor3(231, 231, 236)),
        [336] = new WebBrickColor(336, "Fog",		                new WebColor3(199, 212, 228)),
        [337] = new WebBrickColor(337, "Salmon",		            new WebColor3(255, 148, 148)),
        [338] = new WebBrickColor(338, "Terra Cotta",	            new WebColor3(190, 104, 98)),
        [339] = new WebBrickColor(339, "Cocoa",		            new WebColor3(86, 36, 36)),
        [340] = new WebBrickColor(340, "Wheat",		            new WebColor3(241, 231, 199)),
        [341] = new WebBrickColor(341, "Buttermilk",	            new WebColor3(254, 243, 187)),
        [342] = new WebBrickColor(342, "Mauve",		            new WebColor3(224, 178, 208)),
        [343] = new WebBrickColor(343, "Sunrise",		            new WebColor3(212, 144, 189)),
        [344] = new WebBrickColor(344, "Tawny",		            new WebColor3(150, 85, 85)),
        [345] = new WebBrickColor(345, "Rust",		                new WebColor3(143, 76, 42)),
        [346] = new WebBrickColor(346, "Cashmere",		            new WebColor3(211, 190, 150)),
        [347] = new WebBrickColor(347, "Khaki",		            new WebColor3(226, 220, 188)),
        [348] = new WebBrickColor(348, "Lily white",	            new WebColor3(237, 234, 234)),
        [349] = new WebBrickColor(349, "Seashell",		            new WebColor3(233, 218, 218)),
        [350] = new WebBrickColor(350, "Burgundy",		            new WebColor3(136, 62, 62)),
        [351] = new WebBrickColor(351, "Cork",		                new WebColor3(188, 155, 93)),
        [352] = new WebBrickColor(352, "Burlap",		            new WebColor3(199, 172, 120)),
        [353] = new WebBrickColor(353, "Beige",		            new WebColor3(202, 191, 163)),
        [354] = new WebBrickColor(354, "Oyster",		            new WebColor3(187, 179, 178)),
        [355] = new WebBrickColor(355, "Pine Cone",		        new WebColor3(108, 88, 75)),
        [356] = new WebBrickColor(356, "Fawn brown",		        new WebColor3(160, 132, 79)),
        [357] = new WebBrickColor(357, "Hurricane grey",	        new WebColor3(149, 137, 136)),
        [358] = new WebBrickColor(358, "Cloudy grey",		        new WebColor3(171, 168, 158)),
        [359] = new WebBrickColor(359, "Linen",		            new WebColor3(175, 148, 131)),
        [360] = new WebBrickColor(360, "Copper",		            new WebColor3(150, 103, 102)),
        [361] = new WebBrickColor(361, "Dirt brown",		        new WebColor3(86, 66, 54)),
        [362] = new WebBrickColor(362, "Bronze",		            new WebColor3(126, 104, 63)),
        [363] = new WebBrickColor(363, "Flint",		            new WebColor3(105, 102, 92)),
        [364] = new WebBrickColor(364, "Dark taupe",		        new WebColor3(90, 76, 66)),
        [365] = new WebBrickColor(365, "Burnt Sienna",		        new WebColor3(106, 57, 9)),
        [1001] = new WebBrickColor(1001, "Institutional white",	new WebColor3(248, 248, 248)),
        [1002] = new WebBrickColor(1002, "Mid gray",		        new WebColor3(205, 205, 205)),
        [1003] = new WebBrickColor(1003, "Really black",	        new WebColor3(17, 17, 17)),
        [1004] = new WebBrickColor(1004, "Really red",		        new WebColor3(255, 0, 0)),
        [1005] = new WebBrickColor(1005, "Deep orange",		    new WebColor3(255, 176, 0)),
        [1006] = new WebBrickColor(1006, "Alder",		            new WebColor3(180, 128, 255)),
        [1007] = new WebBrickColor(1007, "Dusty Rose",		        new WebColor3(163, 75, 75)),
        [1008] = new WebBrickColor(1008, "Olive",		            new WebColor3(193, 190, 66)),
        [1009] = new WebBrickColor(1009, "New Yeller",		        new WebColor3(255, 255, 0)),
        [1010] = new WebBrickColor(1010, "Really blue",		    new WebColor3(0, 0, 255)),
        [1011] = new WebBrickColor(1011, "Navy blue",		        new WebColor3(0, 32, 96)),
        [1012] = new WebBrickColor(1012, "Deep blue",		        new WebColor3(33, 84, 185)),
        [1013] = new WebBrickColor(1013, "Cyan",		            new WebColor3(4, 175, 236)),
        [1014] = new WebBrickColor(1014, "CGA brown",		        new WebColor3(170, 85, 0)),
        [1015] = new WebBrickColor(1015, "Magenta",		        new WebColor3(170, 0, 170)),
        [1016] = new WebBrickColor(1016, "Pink",		            new WebColor3(255, 102, 204)),
        [1017] = new WebBrickColor(1017, "Deep orange",		    new WebColor3(255, 175, 0)),
        [1018] = new WebBrickColor(1018, "Teal",		            new WebColor3(18, 238, 212)),
        [1019] = new WebBrickColor(1019, "Toothpaste",		        new WebColor3(0, 255, 255)),
        [1020] = new WebBrickColor(1020, "Lime green",		        new WebColor3(0, 255, 0)),
        [1021] = new WebBrickColor(1021, "Camo",		            new WebColor3(58, 125, 21)),
        [1022] = new WebBrickColor(1022, "Grime",		            new WebColor3(127, 142, 100)),
        [1023] = new WebBrickColor(1023, "Lavender",		        new WebColor3(140, 91, 159)),
        [1024] = new WebBrickColor(1024, "Pastel light blue",		new WebColor3(175, 221, 255)),
        [1025] = new WebBrickColor(1025, "Pastel orange",		    new WebColor3(255, 201, 201)),
        [1026] = new WebBrickColor(1026, "Pastel violet",		    new WebColor3(177, 167, 255)),
        [1027] = new WebBrickColor(1027, "Pastel blue-green",		new WebColor3(159, 243, 233)),
        [1028] = new WebBrickColor(1028, "Pastel green",		    new WebColor3(204, 255, 204)),
        [1029] = new WebBrickColor(1029, "Pastel yellow",		    new WebColor3(255, 255, 204)),
        [1030] = new WebBrickColor(1030, "Pastel brown",		    new WebColor3(255, 204, 153)),
        [1031] = new WebBrickColor(1031, "Royal purple",		    new WebColor3(98, 37, 209)),
        [1032] = new WebBrickColor(1032, "Hot pink",		        new WebColor3(255, 0, 19))
    };
    private static readonly Dictionary<int, int> PalleteToIndex = new Dictionary<int, int>()
    {
        [0] = 141,
        [1] = 301,
        [2] = 107,
        [3] = 26,
        [4] = 1012,
        [5] = 303,
        [6] = 1011,
        [7] = 304,
        [8] = 28,
        [9] = 1018,
        [10] = 302,
        [11] = 305,
        [12] = 306,
        [13] = 307,
        [14] = 308,
        [15] = 1021,
        [16] = 309,
        [17] = 310,
        [18] = 1019,
        [19] = 135,
        [20] = 102,
        [21] = 23,
        [22] = 1010,
        [23] = 312,
        [24] = 313,
        [25] = 37,
        [26] = 1022,
        [27] = 1020,
        [28] = 1027,
        [29] = 311,
        [30] = 315,
        [31] = 1023,
        [32] = 1031,
        [33] = 316,
        [34] = 151,
        [35] = 317,
        [36] = 318,
        [37] = 319,
        [38] = 1024,
        [39] = 314,
        [40] = 1013,
        [41] = 1006,
        [42] = 321,
        [43] = 322,
        [44] = 104,
        [45] = 1008,
        [46] = 119,
        [47] = 323,
        [48] = 324,
        [49] = 325,
        [50] = 320,
        [51] = 11,
        [52] = 1026,
        [53] = 1016,
        [54] = 1032,
        [55] = 1015,
        [56] = 327,
        [57] = 1005,
        [58] = 1009,
        [59] = 29,
        [60] = 328,
        [61] = 1028,
        [62] = 208,
        [63] = 45,
        [64] = 329,
        [65] = 330,
        [66] = 331,
        [67] = 1004,
        [68] = 21,
        [69] = 332,
        [70] = 333,
        [71] = 24,
        [72] = 334,
        [73] = 226,
        [74] = 1029,
        [75] = 335,
        [76] = 336,
        [77] = 342,
        [78] = 343,
        [79] = 338,
        [80] = 1007,
        [81] = 339,
        [82] = 133,
        [83] = 106,
        [84] = 340,
        [85] = 341,
        [86] = 1001,
        [87] = 1,
        [88] = 9,
        [89] = 1025,
        [90] = 337,
        [91] = 344,
        [92] = 345,
        [93] = 1014,
        [94] = 105,
        [95] = 346,
        [96] = 347,
        [97] = 348,
        [98] = 349,
        [99] = 1030,
        [100] = 125,
        [101] = 101,
        [102] = 350,
        [103] = 192,
        [104] = 351,
        [105] = 352,
        [106] = 353,
        [107] = 354,
        [108] = 1002,
        [109] = 5,
        [110] = 18,
        [111] = 217,
        [112] = 355,
        [113] = 356,
        [114] = 153,
        [115] = 357,
        [116] = 358,
        [117] = 359,
        [118] = 360,
        [119] = 38,
        [120] = 361,
        [121] = 362,
        [122] = 199,
        [123] = 194,
        [124] = 363,
        [125] = 364,
        [126] = 365,
        [127] = 1003
    };

    public static WebBrickColor[] AllBrickColors => AllColors.Values.ToArray();

    public static readonly WebBrickColor White = GetBrickColorByIndex(1);
    public static readonly WebBrickColor MediumStoneGrey = GetBrickColorByIndex(194);
    public static readonly WebBrickColor DarkStoneGrey = GetBrickColorByIndex(199);
    public static readonly WebBrickColor Black = GetBrickColorByIndex(26);
    public static readonly WebBrickColor Red = GetBrickColorByIndex(21);
    public static readonly WebBrickColor Yellow = GetBrickColorByIndex(24);
    public static readonly WebBrickColor Green = GetBrickColorByIndex(28);
    public static readonly WebBrickColor Blue = GetBrickColorByIndex(23);

    private static Random rng = new();

    public WebBrickColor(int index, string name, WebColor3 corresponding)
    {
        Index = index;
        Name = name;
        WebColor3 = corresponding;
    }

    public static WebBrickColor Random()
    {
        return AllBrickColors[rng.Next() % AllColors.Count];
    }
    public static WebBrickColor GetBrickColorByPalleteIndex(int id)
    {
        if (!PalleteToIndex.TryGetValue(id, out int regularid))
            return MediumStoneGrey;
        return GetBrickColorByIndex(regularid);
    }
    public static WebBrickColor GetBrickColorByIndex(int index)
    {
        if (!AllColors.ContainsKey(index))
            return MediumStoneGrey;
        return AllColors[index];
    }
    public static WebBrickColor GetBrickColorByName(string name)
    {
        for (int i = 0; i < AllColors.Count; i++)
        {
            KeyValuePair<int, WebBrickColor> brickColor = AllColors.ElementAt(i);
            if (brickColor.Value.Name.ToLowerInvariant().Trim() == name.ToLowerInvariant().Trim())
                return brickColor.Value;
        }
        return MediumStoneGrey;
    }
    // is this way too overengineered
    public static WebBrickColor GetBrickColorByClosestWebColor3(WebColor3 myColor)
    {
        WebBrickColor current = MediumStoneGrey;
        float closeness = -29329882824;
        for (int i = 0; i < AllColors.Count; i++)
        {
            KeyValuePair<int, WebBrickColor> brickColor = AllColors.ElementAt(i);
            WebColor3 sample = brickColor.Value.WebColor3;
            Vector3 tr_sample = new Vector3(sample.R - 128, sample.G - 128, sample.B - 128);
            Vector3 tr_target = new Vector3(myColor.R - 128, myColor.G - 128, myColor.B - 128);
            float dotproduct = Vector3.Dot(tr_sample, tr_target);

            if (dotproduct > closeness)
            {
                current = brickColor.Value;
                closeness = dotproduct;
            }
        }
        return current;
    }
}