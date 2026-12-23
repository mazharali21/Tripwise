using TripWise.Domain;

namespace TripWise.Infrastructure.Seed;

/// <summary>Starting content for the catalog. Image names refer to wwwroot/images/places/{name}.jpg.</summary>
internal static class PakistanCatalog
{
    public static readonly (string Name, string Description)[] Categories =
    [
        ("Mountains", "Valleys, peaks and high-altitude scenery"),
        ("Lakes", "Alpine and lowland lakes"),
        ("Hill Stations", "Cool-weather towns and forest resorts"),
        ("Historical", "Forts, monuments and archaeological sites"),
        ("Religious", "Mosques, shrines and spiritual places"),
        ("City", "Urban culture, food and shopping"),
        ("Coastal", "Beaches and the Arabian Sea coast"),
        ("Desert", "Desert landscapes and safaris"),
        ("Cultural", "Living traditions and local communities"),
        ("Nature", "National parks, forests and viewpoints"),
        ("Accommodation", "Hotels and places to stay"),
        ("Dining", "Restaurants and local food"),
        ("Transport", "Ways to reach and get around destinations"),
        ("Activities", "Things to do")
    ];

    public static readonly (string Name, string Region, string Category, decimal Rating, string Season, string Duration, string Altitude, decimal Cost, string Image, string Description)[] Destinations =
    [
        ("Hunza Valley", "Gilgit-Baltistan", "Mountains", 4.9m, "April - October", "4-6 days", "2,438 m", 65000, "hunza",
            "A mountain valley on the Karakoram Highway surrounded by peaks such as Rakaposhi and Ultar. Karimabad's old forts, apricot blossom in spring and golden poplars in autumn make it one of Pakistan's best-loved destinations."),
        ("Skardu", "Gilgit-Baltistan", "Mountains", 4.8m, "May - September", "5-7 days", "2,228 m", 75000, "skardu",
            "The main town of Baltistan and the gateway to K2 and the great Karakoram glaciers. Clear lakes, cold deserts, historic forts and the high plains of Deosai are all within day-trip distance."),
        ("Naran & Kaghan", "Khyber Pakhtunkhwa", "Lakes", 4.7m, "June - September", "3-4 days", "2,409 m", 38000, "naran-kaghan",
            "A green alpine valley along the Kunhar River, known for Lake Saiful Muluk, trout fishing and the drive over Babusar Pass. Snow closes the upper valley for much of the winter."),
        ("Swat Valley", "Khyber Pakhtunkhwa", "Mountains", 4.7m, "April - October", "3-5 days", "980 m", 35000, "swat",
            "A valley of rivers, pine forests and Buddhist heritage. Visit Kalam and Mahodand Lake in summer, or Malam Jabba for skiing and the chairlift in winter."),
        ("Neelum Valley", "Azad Kashmir", "Mountains", 4.7m, "May - September", "4-5 days", "1,500 m", 36000, "neelum",
            "A long forested valley following the Neelum River through Azad Kashmir, with wooden villages, the ancient site at Sharda and trekking routes to Ratti Gali Lake."),
        ("Murree", "Punjab", "Hill Stations", 4.2m, "Year-round", "2-3 days", "2,291 m", 22000, "murree",
            "Pakistan's best-known hill station, a short drive from Islamabad. Expect pine-covered ridges, colonial-era buildings, chairlifts and snowfall in winter."),
        ("Fairy Meadows", "Gilgit-Baltistan", "Nature", 4.8m, "June - September", "3-4 days", "3,300 m", 55000, "fairy-meadows",
            "A grassland camp facing the north side of Nanga Parbat, the ninth-highest mountain in the world. It is reached by a jeep track from Raikot Bridge followed by a trek on foot."),
        ("Lahore", "Punjab", "City", 4.8m, "October - March", "3-4 days", "217 m", 30000, "lahore",
            "The cultural capital of Pakistan. Mughal landmarks, the lanes of the Walled City, food streets and lively bazaars fill several days of exploring."),
        ("Islamabad", "Islamabad Capital Territory", "City", 4.6m, "September - April", "2-3 days", "540 m", 28000, "islamabad",
            "The planned, tree-lined capital at the foot of the Margalla Hills. Combine Faisal Mosque and Pakistan Monument with hiking trails and a day trip to Taxila."),
        ("Karachi", "Sindh", "City", 4.4m, "November - February", "3-4 days", "10 m", 32000, "karachi",
            "Pakistan's largest city and main seaport. Beaches, colonial architecture, museums and an outstanding food scene sit alongside the mausoleum of Muhammad Ali Jinnah."),
        ("Mohenjo-daro", "Sindh", "Historical", 4.6m, "November - February", "1-2 days", "47 m", 20000, "mohenjo-daro",
            "A UNESCO World Heritage Site and one of the largest cities of the Indus Valley Civilization, built around 2500 BCE. Its planned streets, drains and Great Bath are still visible."),
        ("Chitral & Kalash Valleys", "Khyber Pakhtunkhwa", "Cultural", 4.7m, "May - September", "4-6 days", "1,494 m", 52000, "chitral",
            "Remote valleys below Tirich Mir, home to the Kalash community and its seasonal festivals. Ask before taking photographs and support local guesthouses and guides."),
        ("Gwadar", "Balochistan", "Coastal", 4.4m, "November - March", "2-3 days", "Sea level", 45000, "gwadar",
            "A port city on the Arabian Sea with a hammerhead-shaped peninsula, quiet beaches and dramatic cliffs. The drive along the Makran Coastal Highway is an attraction in itself."),
        ("Hingol National Park", "Balochistan", "Nature", 4.6m, "November - February", "2 days", "Up to 1,500 m", 26000, "hingol",
            "A vast park of wind-carved rock, mud volcanoes and beaches along the Makran coast. The Princess of Hope rock formation is its most photographed landmark."),
        ("Cholistan Desert", "Punjab", "Desert", 4.5m, "November - February", "2-3 days", "112 m", 27000, "cholistan",
            "A sweep of desert south of Bahawalpur, dominated by the huge bastions of Derawar Fort. Winter brings camel safaris, clear night skies and an annual jeep rally."),
        ("Multan", "Punjab", "Religious", 4.4m, "October - March", "2 days", "122 m", 20000, "multan",
            "The City of Saints, known for blue-tiled Sufi shrines, handmade pottery, embroidery and sohan halwa. It is among the oldest inhabited cities in South Asia."),
        ("Ziarat", "Balochistan", "Hill Stations", 4.3m, "April - October", "2 days", "2,543 m", 30000, "ziarat",
            "A cool hill town surrounded by one of the world's largest juniper forests, and home to the Quaid-e-Azam Residency where Jinnah spent his final days.")
    ];

    public static readonly (string Name, string Destination, string Category, string Season, string? Hours, decimal? Fee, string Image, string Description)[] Attractions =
    [
        ("Baltit Fort", "Hunza Valley", "Historical", "April - October", "Daytime, daily", 1000, "baltit-fort", "The restored former residence of the Mirs of Hunza, standing above Karimabad with views across the valley."),
        ("Altit Fort", "Hunza Valley", "Historical", "April - October", "Daytime, daily", 1000, "altit-fort", "Hunza's older fort, set on a cliff above the river beside a traditional village and garden."),
        ("Attabad Lake", "Hunza Valley", "Lakes", "May - October", null, null, "attabad-lake", "A bright turquoise lake formed by a landslide in 2010, now popular for boating and lakeside stays."),
        ("Passu Cones", "Hunza Valley", "Mountains", "April - October", null, null, "passu-cones", "A line of sharp, cathedral-like peaks seen from the Karakoram Highway in upper Hunza."),
        ("Lower Kachura Lake", "Skardu", "Lakes", "April - October", null, 1000, "shangrila", "Better known as Shangrila Lake, a small lake ringed by orchards and mountains outside Skardu."),
        ("Shigar Fort", "Skardu", "Historical", "April - October", "Daytime, daily", 1000, "shigar-fort", "A 17th-century Balti fort-palace carefully restored as a museum and heritage residence."),
        ("Deosai National Park", "Skardu", "Nature", "July - September", null, 500, "deosai", "One of the highest plateaus in the world, with summer wildflowers and a protected population of brown bears."),
        ("Lake Saiful Muluk", "Naran & Kaghan", "Lakes", "June - September", null, null, "naran-kaghan", "An alpine lake at about 3,200 metres, reflecting Malika Parbat. Reached by jeep or on foot from Naran."),
        ("Babusar Pass", "Naran & Kaghan", "Mountains", "July - September", null, null, "babusar", "A 4,173-metre pass linking the Kaghan Valley with the Karakoram Highway at Chilas."),
        ("Siri Paye Meadows", "Naran & Kaghan", "Nature", "May - September", null, null, "siri-paye", "High green meadows above Shogran, reached by jeep and often wrapped in cloud."),
        ("Malam Jabba", "Swat Valley", "Hill Stations", "Year-round", "Daytime, daily", 500, "malam-jabba", "Pakistan's best-known ski resort, with a chairlift and zipline that run outside the snow season too."),
        ("Mahodand Lake", "Swat Valley", "Lakes", "May - September", null, null, "mahodand", "The 'Lake of Fishes' in the Ushu Valley, reached by jeep from Kalam through forest and meadows."),
        ("Sharda Peeth", "Neelum Valley", "Historical", "May - September", null, null, "sharda", "Ruins of an ancient temple and centre of learning overlooking the Neelum River."),
        ("Ratti Gali Lake", "Neelum Valley", "Lakes", "July - August", null, null, "ratti-gali", "A glacial lake at roughly 3,700 metres, reached by jeep and a trek from Dowarian."),
        ("Patriata Chairlift", "Murree", "Nature", "Year-round", "Daytime, daily", 1000, "patriata", "A chairlift and cable car over pine forest at New Murree."),
        ("Ayubia National Park", "Murree", "Nature", "April - October", "Daytime, daily", 300, "ayubia", "Shaded forest trails, including the well-known Pipeline Walk between Ayubia and Dunga Gali."),
        ("Raikot Jeep Track", "Fairy Meadows", "Mountains", "June - September", null, null, "raikot-track", "The narrow mountain track from Raikot Bridge towards the Fairy Meadows trailhead. Local drivers only."),
        ("Badshahi Mosque", "Lahore", "Religious", "October - March", "Open daily outside prayer times", 0, "lahore", "A monumental Mughal mosque completed in 1673 under Emperor Aurangzeb."),
        ("Lahore Fort", "Lahore", "Historical", "October - March", "Daytime, daily", 100, "lahore-fort", "A UNESCO-listed citadel with the Sheesh Mahal, Naulakha Pavilion and Picture Wall."),
        ("Shalimar Gardens", "Lahore", "Historical", "February - April", "Daytime, daily", 100, "shalimar", "A terraced Mughal garden with fountains and pavilions, inscribed by UNESCO together with Lahore Fort."),
        ("Minar-e-Pakistan", "Lahore", "Historical", "October - March", "Daily", 0, "minar", "A tower marking the site where the Lahore Resolution was passed in 1940."),
        ("Wagah Border Ceremony", "Lahore", "Cultural", "October - March", "Late afternoon, daily", 0, "wagah", "The daily flag-lowering ceremony at the border crossing between Pakistan and India."),
        ("Faisal Mosque", "Islamabad", "Religious", "Year-round", "Open daily outside prayer times", 0, "faisal-mosque", "The national mosque, with a tent-inspired design set against the Margalla Hills."),
        ("Daman-e-Koh", "Islamabad", "Nature", "Year-round", "Daily", 0, "daman-e-koh", "A viewpoint in the Margalla Hills overlooking the whole of Islamabad."),
        ("Pakistan Monument", "Islamabad", "Historical", "Year-round", "Daily", 100, "pakistan-monument", "A petal-shaped national monument with a museum at Shakarparian."),
        ("Mazar-e-Quaid", "Karachi", "Historical", "November - February", "Daytime, daily", 50, "karachi", "The white marble mausoleum of Pakistan's founder, Muhammad Ali Jinnah."),
        ("Clifton Beach", "Karachi", "Coastal", "November - February", null, 0, "clifton", "Karachi's busiest beach, known as Sea View, with camel rides and evening food stalls."),
        ("Mohatta Palace", "Karachi", "Historical", "November - February", "Closed on Mondays", 100, "mohatta", "A 1927 palace in pink Jodhpur stone, now a museum with changing exhibitions."),
        ("The Great Bath", "Mohenjo-daro", "Historical", "November - February", "Daytime, daily", 300, "great-bath", "A brick-lined tank thought to be one of the earliest public water tanks in the ancient world."),
        ("Shahi Mosque Chitral", "Chitral & Kalash Valleys", "Religious", "May - September", "Open daily outside prayer times", 0, "chitral-mosque", "A white 1920s mosque beside the Chitral River and the old royal fort."),
        ("Chitral Fort", "Chitral & Kalash Valleys", "Historical", "May - September", null, null, "chitral-fort", "The riverside fort of the former Mehtars of Chitral, with Tirich Mir in the distance."),
        ("Makran Coastal Highway", "Hingol National Park", "Coastal", "November - February", null, null, "hingol-highway", "A dramatic road through eroded rock formations and along the Arabian Sea."),
        ("Derawar Fort", "Cholistan Desert", "Historical", "November - February", null, null, "cholistan", "A square desert fortress whose forty bastions rise about 30 metres above the sand."),
        ("Shrine of Shah Rukn-e-Alam", "Multan", "Religious", "October - March", "Daily", 0, "multan", "A 14th-century brick and blue-tile mausoleum that defines Multan's skyline."),
        ("Quaid-e-Azam Residency", "Ziarat", "Historical", "April - October", "Daytime, daily", null, "ziarat", "A wooden 19th-century residence where Muhammad Ali Jinnah stayed in 1948."),
        ("Ziarat Juniper Forest", "Ziarat", "Nature", "April - October", null, null, "juniper", "An ancient juniper ecosystem with trees estimated to be thousands of years old.")
    ];

    public static readonly (string Name, string Destination, decimal Stars, decimal Price, string Address, string Amenities, string? Image, string Description)[] Hotels =
    [
        ("Hunza Serena Inn", "Hunza Valley", 4, 38000, "Karimabad, Hunza", "Restaurant, mountain views, Wi-Fi, parking", "hotel-hunza-serena", "A comfortable inn in Karimabad with terraces facing Rakaposhi."),
        ("Shangrila Resort Skardu", "Skardu", 4, 45000, "Lower Kachura Lake, Skardu", "Lakeside restaurant, gardens, boating, parking", "shangrila", "Red-roofed cottages around Lower Kachura Lake, one of the most recognisable resorts in the north."),
        ("Serena Shigar Fort", "Skardu", 4, 42000, "Shigar Valley, Baltistan", "Heritage rooms, restaurant, garden, museum", "shigar-fort", "A heritage stay inside the restored 17th-century Shigar Fort."),
        ("Swat Serena Hotel", "Swat Valley", 4, 36000, "Saidu Sharif, Swat", "Restaurant, lawns, Wi-Fi, parking", "hotel-swat-serena", "A long-established hotel in Saidu Sharif with colonial-style architecture and wide lawns."),
        ("Pearl Continental Malam Jabba", "Swat Valley", 5, 48000, "Malam Jabba, Swat", "Ski access, restaurant, heating, Wi-Fi", "hotel-malam-jabba", "A mountain resort beside the Malam Jabba ski slope and chairlift."),
        ("Pearl Continental Bhurban", "Murree", 5, 52000, "Bhurban, Murree", "Pool, spa, restaurants, golf nearby", "hotel-pc-bhurban", "A large hill resort outside Murree with valley views and family facilities."),
        ("Faletti's Hotel", "Lahore", 5, 32000, "Egerton Road, Lahore", "Restaurants, gardens, Wi-Fi, parking", "hotel-falettis", "A historic hotel founded in 1880, close to the Mall Road."),
        ("Islamabad Serena Hotel", "Islamabad", 5, 75000, "Khayaban-e-Suhrwardy, Islamabad", "Pool, spa, restaurants, gym, Wi-Fi", null, "A luxury hotel with landscaped gardens and craft-inspired interiors near the Diplomatic Enclave."),
        ("Pearl Continental Karachi", "Karachi", 5, 42000, "Club Road, Karachi", "Pool, gym, restaurants, Wi-Fi", "hotel-pc-karachi", "A central five-star hotel close to Karachi's business district."),
        ("Avari Towers Karachi", "Karachi", 5, 40000, "Fatima Jinnah Road, Karachi", "Pool, gym, restaurants, Wi-Fi", "hotel-avari", "A landmark high-rise hotel in the centre of Karachi.")
    ];

    public static readonly (string Name, string Destination, string Cuisine, int Level, decimal Price, string Address, string? Image, string Description)[] Restaurants =
    [
        ("Haveli Restaurant", "Lahore", "Mughlai", 3, 3500, "Fort Road Food Street, Lahore", "haveli", "Rooftop dining in a restored haveli with a direct view of Badshahi Mosque."),
        ("Fort Road Food Street", "Lahore", "Lahori", 2, 2200, "Fort Road, Walled City, Lahore", "food-street", "A pedestrian street of traditional restaurants beside the Walled City, best after sunset."),
        ("Port Grand", "Karachi", "Multi-cuisine", 3, 3000, "Napier Mole Bridge, Karachi", "port-grand", "A waterfront food and entertainment complex along a historic harbour bridge."),
        ("Burns Road Food Street", "Karachi", "Karachi street food", 1, 1000, "Burns Road, Karachi", "nihari", "Karachi's classic food street, famous for nihari, kebabs, haleem and rabri. Photo: beef nihari."),
        ("Student Biryani", "Karachi", "Biryani", 1, 900, "Saddar, Karachi", "biryani", "A well-known Karachi name for spicy, affordable biryani. Photo: degi biryani."),
        ("Savour Foods", "Islamabad", "Pulao", 1, 900, "Blue Area, Islamabad", null, "A popular local chain known for chicken pulao served with shami kebab."),
        ("Cafe de Hunza", "Hunza Valley", "Cafe", 2, 1200, "Main Bazaar, Karimabad", null, "A small Karimabad cafe known for coffee and walnut cake.")
    ];

    public static readonly (string Name, string Destination, string Type, int Minutes, string Difficulty, decimal Price, string? Image, string Description)[] Activities =
    [
        ("Attabad Lake boating", "Hunza Valley", "Boating", 60, "Easy", 2500, "attabad-lake", "A boat trip across the turquoise lake, with jet skis available in season."),
        ("Deosai jeep safari", "Skardu", "Jeep safari", 600, "Moderate", 12000, "deosai", "A full-day shared jeep trip across the Deosai plains to Sheosar Lake."),
        ("Nanga Parbat viewpoint trek", "Fairy Meadows", "Trekking", 360, "Challenging", 5000, "fairy-meadows", "A guided hike from Fairy Meadows to Beyal Camp and the Nanga Parbat viewpoint."),
        ("Malam Jabba zipline and chairlift", "Swat Valley", "Adventure", 120, "Easy", 2500, "malam-jabba", "Ride the chairlift and zipline above the forested slopes."),
        ("Walled City heritage walk", "Lahore", "Heritage tour", 180, "Easy", 2000, "lahore-fort", "A guided walk from Delhi Gate through old bazaars and havelis."),
        ("Margalla Hills Trail 3", "Islamabad", "Hiking", 180, "Moderate", 0, "daman-e-koh", "A popular marked hiking trail with views across the capital."),
        ("Cholistan camel safari", "Cholistan Desert", "Desert safari", 180, "Easy", 4000, "cholistan", "A sunset camel ride near Derawar Fort."),
        ("Kalash village walk", "Chitral & Kalash Valleys", "Cultural tour", 180, "Easy", 3000, "chitral", "A respectful guided visit to a Kalash village with a local host.")
    ];

    public static readonly (string Name, string Destination, TransportationMode Mode, decimal Price, string? Image, string Description)[] Transport =
    [
        ("Islamabad to Gilgit flight", "Hunza Valley", TransportationMode.Other, 25000, "pia", "A short, weather-dependent flight to Gilgit, followed by a road transfer to Hunza."),
        ("Islamabad to Hunza coach", "Hunza Valley", TransportationMode.Bus, 7500, null, "Overnight coach along the Karakoram Highway. Allow most of a day."),
        ("Islamabad to Skardu flight", "Skardu", TransportationMode.Other, 27000, null, "A scenic flight past Nanga Parbat, subject to weather."),
        ("Naran to Saiful Muluk jeep", "Naran & Kaghan", TransportationMode.RentalCar, 6000, null, "A shared 4x4 with a local driver from Naran bazaar to the lake."),
        ("Islamabad to Swat coach", "Swat Valley", TransportationMode.Bus, 2500, null, "Regular coaches by motorway to Mingora."),
        ("Raikot Bridge to Tato jeep", "Fairy Meadows", TransportationMode.RentalCar, 16000, "raikot-track", "The local jeep service to the Fairy Meadows trailhead. Price is per jeep."),
        ("Lahore Metrobus", "Lahore", TransportationMode.Bus, 50, "metrobus", "Rapid-transit buses on a dedicated corridor through the city."),
        ("Karachi to Lahore train", "Lahore", TransportationMode.Train, 8000, "train", "Long-distance Pakistan Railways service between the two largest cities."),
        ("Islamabad to Murree van", "Murree", TransportationMode.Bus, 800, null, "Frequent vans on the Murree Expressway.")
    ];
}
