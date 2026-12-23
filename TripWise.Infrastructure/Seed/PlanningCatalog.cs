using TripWise.Domain;

namespace TripWise.Infrastructure.Seed;

/// <summary>
/// Data the trip planner needs on top of <see cref="PakistanCatalog"/>. Prices are planning estimates in PKR.
/// Mobile signal figures are the 4G signal confidence levels published in PTA quality of service surveys.
/// </summary>
internal static class PlanningCatalog
{
    /// <summary>Budget room per night, simple meal per person, local transport per person per day, car with driver per day, and an optional public route.</summary>
    public static readonly (string Destination, decimal Room, decimal Meal, decimal Local, decimal Car, string? Route, TransportationMode Mode, decimal Fare)[] Costs =
    [
        ("Hunza Valley", 4500, 600, 700, 14000, null, TransportationMode.Bus, 0),
        ("Skardu", 5000, 600, 700, 15000, "Islamabad to Skardu coach", TransportationMode.Bus, 8500),
        ("Naran & Kaghan", 4500, 600, 800, 13000, "Islamabad to Naran van", TransportationMode.Bus, 3000),
        ("Swat Valley", 3500, 500, 600, 11000, null, TransportationMode.Bus, 0),
        ("Neelum Valley", 3500, 500, 700, 13000, "Islamabad to Sharda van via Muzaffarabad", TransportationMode.Bus, 3000),
        ("Murree", 3500, 450, 500, 9000, null, TransportationMode.Bus, 0),
        ("Fairy Meadows", 4000, 800, 300, 14000, "Islamabad to Fairy Meadows trailhead, coach and shared jeep seat", TransportationMode.Bus, 8500),
        ("Lahore", 4000, 500, 250, 8000, "Islamabad to Lahore coach", TransportationMode.Bus, 2800),
        ("Islamabad", 4500, 500, 250, 8000, "Lahore to Islamabad coach", TransportationMode.Bus, 2800),
        ("Karachi", 4500, 500, 300, 8000, "Lahore to Karachi train", TransportationMode.Train, 8000),
        ("Mohenjo-daro", 3000, 400, 500, 10000, "Karachi to Larkana coach", TransportationMode.Bus, 2500),
        ("Chitral & Kalash Valleys", 3500, 500, 700, 14000, "Islamabad to Chitral coach", TransportationMode.Bus, 4000),
        ("Gwadar", 5000, 600, 600, 12000, "Karachi to Gwadar coach", TransportationMode.Bus, 4000),
        ("Hingol National Park", 3500, 600, 1200, 13000, "Karachi to Hingol coach", TransportationMode.Bus, 2000),
        ("Cholistan Desert", 3500, 450, 800, 10000, "Lahore to Bahawalpur coach", TransportationMode.Bus, 2500),
        ("Multan", 3500, 400, 250, 8000, "Lahore to Multan coach", TransportationMode.Bus, 2000),
        ("Ziarat", 3500, 500, 600, 11000, "Quetta to Ziarat van", TransportationMode.Bus, 1000)
    ];

    private const string Pta = "PTA quality of service survey, ";

    /// <summary>Networks in ranked order. The place says where the survey was actually taken, which is not always the destination itself.</summary>
    public static readonly (string Destination, string Place, string Source, (string Name, decimal? Signal)[] Networks)[] Networks =
    [
        ("Murree", "Murree", Pta + "Q4 2025", [("Ufone", 99.57m), ("Zong", 99.24m), ("Jazz", 86.67m), ("Telenor", 72.19m)]),
        ("Swat Valley", "Mingora", Pta + "Q4 2025", [("Zong", 100m), ("Telenor", 100m), ("Ufone", 99.70m), ("Jazz", 94.80m)]),
        ("Gwadar", "Gwadar", Pta + "Q4 2025", [("Zong", 97.74m), ("Ufone", 96.88m), ("Jazz", 92.60m), ("Telenor", 92.37m)]),
        ("Ziarat", "Quetta, the nearest surveyed city", Pta + "Q4 2025", [("Jazz", 98.88m), ("Zong", 97.59m), ("Ufone", 97.31m), ("Telenor", 95.09m)]),
        ("Naran & Kaghan", "Mansehra, on the road to Naran", Pta + "Q2 2025", [("Zong", 98.76m), ("Telenor", 97.52m), ("Ufone", 96.26m), ("Jazz", 95.31m)]),
        ("Karachi", "Karachi Central", Pta + "Q2 2025", [("Zong", 99.15m), ("Ufone", 98.93m), ("Jazz", 98.19m), ("Telenor", 95.28m)]),
        ("Multan", "Multan", Pta + "Q2 2025", [("Zong", 99.29m), ("Ufone", 99.22m), ("Jazz", 99.18m), ("Telenor", 91.78m)]),
        ("Mohenjo-daro", "Larkana, the nearest surveyed city", Pta + "Q2 2025", [("Jazz", 99.67m), ("Zong", 99.61m), ("Ufone", 98.65m), ("Telenor", 92.27m)]),
        ("Cholistan Desert", "Bahawalpur, not the open desert", Pta + "Q2 2025", [("Jazz", 99.03m), ("Zong", 98.46m), ("Telenor", 92.70m), ("Ufone", 86.22m)]),
        ("Islamabad", "Islamabad", Pta + "Q1 2025", [("Ufone", 99.21m), ("Jazz", 98.32m), ("Zong", 98.05m), ("Telenor", 94.64m)]),
        ("Hingol National Park", "Hub, on the road from Karachi", Pta + "Q1 2025", [("Jazz", 98.91m), ("Ufone", 98.75m), ("Zong", 98.64m), ("Telenor", 92.49m)]),
        ("Lahore", "11 cities including Lahore, overall result", Pta + "Q2 2026", [("Jazz", null), ("Zong", null), ("Ufone", null), ("Telenor", null)]),
        ("Hunza Valley", "Gilgit-Baltistan, including Hunza", Pta + "Q4 2025", [("SCOM", null), ("Telenor", null)]),
        ("Skardu", "Gilgit-Baltistan, including Shigar", Pta + "Q4 2025", [("SCOM", null), ("Telenor", null)]),
        ("Fairy Meadows", "Gilgit-Baltistan, including Astore", Pta + "Q4 2025", [("SCOM", null), ("Telenor", null)]),
        ("Neelum Valley", "Muzaffarabad, the gateway city", Pta + "Q2 2026", [("SCOM", null)])
    ];

    public static readonly (string Destination, string Name, string Description)[] Foods =
    [
        ("Murree", "Chapli kebab with naan", "Spiced minced-beef patties fried to order at the bazaar stalls."),
        ("Murree", "Kashmiri chai", "Pink salted or sweet tea with crushed nuts, best on a cold evening."),
        ("Murree", "Roasted corn and pakoras", "Cheap street snacks along Mall Road."),
        ("Hunza Valley", "Chapshuro", "Flatbread stuffed with minced meat, onion and herbs."),
        ("Hunza Valley", "Diram fitti", "Sprouted-wheat bread served with apricot kernel oil."),
        ("Hunza Valley", "Apricots and walnut cake", "Fresh in summer, dried all year."),
        ("Skardu", "Prapu", "Balti hand-made noodles in a walnut and herb sauce."),
        ("Skardu", "Mamtu", "Steamed dumplings filled with spiced meat."),
        ("Naran & Kaghan", "Fresh trout", "Grilled or fried trout from the Kunhar River."),
        ("Naran & Kaghan", "Chicken karahi", "Cooked to order at the riverside restaurants."),
        ("Swat Valley", "Swati trout", "River trout, a speciality of Madyan and Kalam."),
        ("Swat Valley", "Chapli kebab", "The Pashtun classic, served with fresh naan."),
        ("Neelum Valley", "Kashmiri kulcha and noon chai", "Crisp bread with salted pink tea."),
        ("Neelum Valley", "Rajma chawal", "Local red beans with rice."),
        ("Fairy Meadows", "Daal, rice and fresh roti", "Simple camp meals. Supplies come up by mule, so choices are few and cost more."),
        ("Lahore", "Nihari and paye", "Slow-cooked breakfast dishes of the Walled City."),
        ("Lahore", "Halwa puri", "The traditional weekend breakfast."),
        ("Lahore", "Fried fish and tikka", "Evening favourites at the food streets."),
        ("Islamabad", "Pulao kebab", "Rawalpindi-style chicken pulao with shami kebab."),
        ("Islamabad", "Chapli kebab", "Served across the city's food streets."),
        ("Karachi", "Biryani", "Karachi's spicy signature rice dish."),
        ("Karachi", "Bun kabab", "The city's favourite street burger."),
        ("Karachi", "Nihari and rabri", "Dinner and dessert on Burns Road."),
        ("Mohenjo-daro", "Palla fish", "River fish, a Sindhi speciality in season."),
        ("Mohenjo-daro", "Sindhi biryani", "Hot, tangy and made with potatoes."),
        ("Chitral & Kalash Valleys", "Ghalmandi", "Thin bread layered with cheese and herbs."),
        ("Chitral & Kalash Valleys", "Walnut bread", "Baked in Kalash homes."),
        ("Gwadar", "Grilled lobster and prawns", "Seafood straight from the harbour."),
        ("Gwadar", "Gwadari halwa", "The town's well-known sweet."),
        ("Hingol National Park", "Balochi sajji", "Whole roasted meat. Carry your own food and water into the park."),
        ("Cholistan Desert", "Sohan halwa", "The famous sweet of southern Punjab."),
        ("Cholistan Desert", "Desert-style saag and bajra roti", "Winter greens with millet bread."),
        ("Multan", "Sohan halwa", "Multan's most famous sweet, sold near the shrines."),
        ("Multan", "Doli roti", "A soft fermented bread, sweet or spiced."),
        ("Ziarat", "Balochi sajji", "Whole lamb or chicken roasted beside an open fire."),
        ("Ziarat", "Kaak", "Hard bread baked around a hot stone.")
    ];

    public static readonly (string Destination, string Name, string Description, string? Phone)[] Help =
    [
        ("Murree", "Murree Traffic Police vehicle recovery",
            "A free service for broken-down or accident-damaged vehicles anywhere in Murree. It takes the vehicle to the nearest workshop. Call Police 15 and ask for the traffic control room.", "15")
    ];

    /// <summary>Sights added so that every destination has enough to fill a trip, including free ones.</summary>
    public static readonly (string Name, string Destination, string Category, string Season, decimal? Fee, double Lat, double Lon, string Description)[] Attractions =
    [
        ("Mall Road", "Murree", "City", "Year-round", 0, 33.9062, 73.3932, "Murree's main promenade, lined with shops, tea stalls and old colonial buildings."),
        ("Kashmir Point", "Murree", "Nature", "Year-round", 0, 33.9174, 73.4111, "The highest viewpoint in town, looking towards the hills of Kashmir."),
        ("Pindi Point", "Murree", "Nature", "Year-round", 0, 33.8929, 73.3794, "A viewpoint on the Rawalpindi side of town, good at sunset."),
        ("Gwadar viewpoint, Koh-e-Batil", "Gwadar", "Coastal", "November - March", 0, 25.1171, 62.3188, "A hilltop view over both bays and the hammerhead peninsula."),
        ("Gwadar fishing harbour", "Gwadar", "Cultural", "November - March", 0, 25.1128, 62.3310, "Wooden boats being built and landed at the old harbour."),
        ("Kund Malir Beach", "Hingol National Park", "Coastal", "November - February", 0, 25.3964, 65.4644, "A long golden beach beside the Makran Coastal Highway."),
        ("Princess of Hope", "Hingol National Park", "Nature", "November - February", 0, 25.4331, 65.2999, "A wind-carved rock figure at Buzi Pass."),
        ("Chandragup mud volcanoes", "Hingol National Park", "Nature", "November - February", 0, 25.4454, 65.8654, "Active mud volcanoes, sacred to Hindu pilgrims. Go with a local guide."),
        ("Arang Kel", "Neelum Valley", "Nature", "May - September", 0, 34.8098, 74.3498, "A meadow village above Kel, reached by a short cable crossing and a steep walk."),
        ("Fairy Meadows viewpoint", "Fairy Meadows", "Mountains", "June - September", 0, 35.3872, 74.5789, "Open grassland with the full Nanga Parbat face ahead."),
        ("Noor Mahal", "Cholistan Desert", "Historical", "November - February", 200, 29.3792, 71.6681, "An 1870s palace of the Nawabs in Bahawalpur."),
        ("Bahawalpur Museum", "Cholistan Desert", "Cultural", "Year-round", 50, 29.3917, 71.6845, "Regional crafts, coins and archaeology."),
        ("Shrine of Bahauddin Zakariya", "Multan", "Religious", "October - March", 0, 30.2004, 71.4770, "A 13th-century shrine on the old fort mound."),
        ("Ghanta Ghar", "Multan", "Historical", "October - March", 0, 30.1988, 71.4679, "The clock tower at the heart of the old city, beside the bazaars."),
        ("Prospect Point", "Ziarat", "Nature", "April - October", 0, 30.3758, 67.7299, "A hilltop view over the juniper valley."),
        ("Bumburet Kalash Valley", "Chitral & Kalash Valleys", "Cultural", "May - September", 0, 35.6975, 71.6823, "The most visited Kalash valley, with a small museum. Ask before taking photographs."),
        ("Stupa Mound", "Mohenjo-daro", "Historical", "November - February", 0, 27.3254, 68.1334, "The highest point of the ruins, overlooking the ancient streets.")
    ];

    /// <summary>Map positions for listings from the original catalog.</summary>
    public static readonly (string Name, double Lat, double Lon)[] Positions =
    [
        ("Baltit Fort", 36.3256, 74.6699), ("Altit Fort", 36.3196, 74.6813), ("Attabad Lake", 36.3129, 74.8652), ("Attabad Lake boating", 36.3129, 74.8652),
        ("Passu Cones", 36.4856, 74.8807), ("Lower Kachura Lake", 35.4282, 75.4546), ("Shigar Fort", 35.4227, 75.7427),
        ("Deosai National Park", 35.1776, 75.6217), ("Deosai jeep safari", 35.1776, 75.6217), ("Lake Saiful Muluk", 34.8818, 73.6957),
        ("Babusar Pass", 35.1459, 74.0466), ("Siri Paye Meadows", 34.6240, 73.4870), ("Malam Jabba", 34.7983, 72.5718),
        ("Malam Jabba zipline and chairlift", 34.7983, 72.5718), ("Mahodand Lake", 35.7130, 72.6510), ("Sharda Peeth", 34.7932, 74.1933),
        ("Ratti Gali Lake", 34.8272, 74.0665), ("Patriata Chairlift", 33.8716, 73.4581), ("Ayubia National Park", 34.0289, 73.4061),
        ("Raikot Jeep Track", 35.4911, 74.5911), ("Nanga Parbat viewpoint trek", 35.3872, 74.5789), ("Badshahi Mosque", 31.5880, 74.3107),
        ("Lahore Fort", 31.5899, 74.3150), ("Shalimar Gardens", 31.5870, 74.3821), ("Minar-e-Pakistan", 31.5923, 74.3093),
        ("Wagah Border Ceremony", 31.6047, 74.5729), ("Walled City heritage walk", 31.5829, 74.3254), ("Faisal Mosque", 33.7300, 73.0380),
        ("Daman-e-Koh", 33.7383, 73.0575), ("Pakistan Monument", 33.6934, 73.0683), ("Margalla Hills Trail 3", 33.7426, 73.0819),
        ("Mazar-e-Quaid", 24.8749, 67.0393), ("Clifton Beach", 24.7939, 67.0389), ("Mohatta Palace", 24.8142, 67.0328),
        ("The Great Bath", 27.3252, 68.1326), ("Shahi Mosque Chitral", 35.8507, 71.7860), ("Chitral Fort", 35.8503, 71.7872),
        ("Kalash village walk", 35.6975, 71.6823), ("Makran Coastal Highway", 25.4317, 65.3003), ("Derawar Fort", 28.7681, 71.3342),
        ("Cholistan camel safari", 28.7699, 71.3367), ("Shrine of Shah Rukn-e-Alam", 30.1987, 71.4724), ("Quaid-e-Azam Residency", 30.3788, 67.7261),
        ("Hunza Serena Inn", 36.3194, 74.6660), ("Shangrila Resort Skardu", 35.4276, 75.4557), ("Serena Shigar Fort", 35.4227, 75.7427),
        ("Swat Serena Hotel", 34.7513, 72.3574), ("Pearl Continental Malam Jabba", 34.7998, 72.5715), ("Pearl Continental Bhurban", 33.9562, 73.4599),
        ("Faletti's Hotel", 31.5613, 74.3286), ("Islamabad Serena Hotel", 33.7150, 73.1019), ("Pearl Continental Karachi", 24.8476, 67.0260),
        ("Avari Towers Karachi", 24.8523, 67.0319), ("Haveli Restaurant", 31.5870, 74.3114), ("Fort Road Food Street", 31.5870, 74.3114),
        ("Port Grand", 24.8444, 66.9922), ("Burns Road Food Street", 24.8568, 67.0162), ("Savour Foods", 33.7132, 73.0640), ("Cafe de Hunza", 36.3214, 74.6702)
    ];

    /// <summary>Default share of the trip budget per category; admins can change these under Recommendations.</summary>
    public static readonly (string Category, string Name, decimal Min, decimal Max, string Description)[] Rules =
    [
        ("Accommodation", "Places to stay", 0, 45, "The planner will not suggest a hotel that costs more than the maximum share of the budget."),
        ("Dining", "Food", 0, 35, "The planner upgrades simple meals to restaurants up to the maximum share.")
    ];
}
