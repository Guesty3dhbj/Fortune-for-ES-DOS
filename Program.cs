using System;

namespace fortune
{
    class Program
    {
        static void Main(string[] args)
        {
            // Shittness is shit
            // created by the horrendus human
            //                  -Jose
            Random r = new Random();

            // this shit is the same
            // facts and fortune is the fucking same
            string[] words = { "If you blended all the light from every galaxy together, the universe would be a beige color named 'Cosmic Latte.'", "A single teaspoon of matter from a dense neutron star would weigh roughly 6 billion tons on Earth.", "A day on the planet Venus lasts longer than a whole Venetian year; it takes Venus longer to rotate once on its axis than to complete one orbit around the Sun.", "Bananas contain high amounts of potassium-40, making them slightly radioactive. A truck full of them can trip false alarms at radiation sensors in ports.", "No programming is not fun when you are obligated to do something"/*in my case no*/, "Cleopatra lived closer in time to the Moon landing (1969) than she did to the construction of the Great Pyramid of Giza.", "The term 'computer bug' was popularized by Grace Hopper in 1947 when she found a literal moth stuck in a relay of the Harvard Mark II computer.", ": The Linux penguin mascot, Tux, stands for Torvalds UniX"/*everyone knows this*/, "The guidance computer on the Apollo 11 spacecraft had only 2 kilobytes of RAM, which is vastly less memory than a single standard text message.", "Global Positioning System (GPS) satellites must adjust their internal clocks by 38 microseconds a day because time runs faster further away from Earth's gravity, just as predicted by Einstein's theory of relativity.", "The Anglo-Zanzibar War of 1896 holds the record for the briefest war in history, lasting a total of 38 minutes before Zanzibar surrendered.", "The famous French emperor Napoleon Bonaparte was once attacked and chased by a massive horde of thousands of domesticated rabbits during a hunting trip.", "The University of Oxford is older than the Aztec Empire. Teaching at Oxford started around 1096, while the Aztec civilization began around 1325.", "In Mary Shelley's original novel, Frankenstein is the name of the scientist, not the monster. The creature itself has no name and is only referred to as a 'fiend' or 'wretch.'", "Crows can recognize human faces and will gather around a dead crow in what scientists call a 'cacophony' to learn what killed it and avoid the threat.", "The Turritopsis dohrnii jellyfish can reset its cell lineage, effectively reverting back to its juvenile polyp stage after reaching maturity, making it biologically immortal.", "Greenland sharks can live for up to 400 years, meaning there are sharks swimming today that were alive during the Golden Age of Piracy.", };
            
            Console.WriteLine(words[r.Next(0, words.Length)]);
        }
    }
}