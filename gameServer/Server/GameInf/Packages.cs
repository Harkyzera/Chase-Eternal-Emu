using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.GameInf
{
    public struct Package
    {
        public int PackageID;
        public int helm;
        public int upper;
        public int lower;
        public int gloves;
        public int shoes;
        public int weapon;
    }

    public static class Package_sInfo
    {
        public static Package[] PackageList = new Package[43];

        public static void Create_Package(int position, int packageid, int helm, int weapon)
        {
            int CurrentItem = 0;
            PackageList[position].PackageID = packageid;
            PackageList[position].helm = helm;
            CurrentItem = helm;

            PackageList[position].upper = CurrentItem + 10;

            PackageList[position].lower = CurrentItem + 20;
            PackageList[position].gloves = CurrentItem + 30;
            PackageList[position].shoes = CurrentItem + 40;
            PackageList[position].weapon = weapon;
        }

        public static  void LoadPackage_sInfo()
        {
            //Adventurer's
            Create_Package(0, 379810, 379820, 414410);
            Create_Package(1, 379870, 379880, 414420);
            Create_Package(2, 379930, 379940, 414430);
            Create_Package(3, 379990, 380000, 414440);
            Create_Package(4, 38050, 380060, 414450);
            Create_Package(5, 38110, 380120, 414460);
            Create_Package(6, 38170, 380180, 414470);
            Create_Package(7, 38230, 380240, 414480);
            Create_Package(8, 380290, 380300, 414490);
            Create_Package(9, 380350, 380360, 414500);
            Create_Package(10, 448100, 448050, 448110);
            Create_Package(11, 518830, 518840, 522690);
            Create_Package(12, 690520, 690530, 697060);
            Create_Package(13, 704910, 704920, 710900);
            Create_Package(14, 859590, 859600, 865530);
            Create_Package(15, 930770, 930780, 938040);
            Create_Package(16, 1158390, 1158400, 1171340);
            Create_Package(17, 1248490, 1248500, 1261370);
                       
            //Roman Armor Set
            Create_Package(0, 397200, 397210, 421740);
            Create_Package(1, 397260, 397270, 421750);
            Create_Package(2, 397320, 397330, 421760);
            Create_Package(3, 397380, 397390, 421770);
            Create_Package(4, 397440, 397450, 421780);
            Create_Package(5, 397500, 397510, 421790);
            Create_Package(6, 397560, 397570, 421800);
            Create_Package(7, 397620, 397630, 421810);
            Create_Package(8, 397680, 397690, 421820);
            Create_Package(9, 397740, 397750, 421830);
            Create_Package(10, 454430, 454440, 452690);
            Create_Package(11, 520460, 520470, 522700);
            Create_Package(12, 692460, 692470, 696520);
            Create_Package(13, 706850, 706860, 710910);
            Create_Package(14, 861530, 861540, 865540);
            Create_Package(15, 933820, 933830, 938380);
            Create_Package(16, 1162600, 1162610, 1171750);
            Create_Package(17, 1252700, 1252710, 1261780);

            //Elite Roman Armor Set           
            Create_Package(0, 397200, 397210, 421740);
            Create_Package(1, 397260, 397270, 421750);
            Create_Package(2, 397320, 397330, 421760);
            Create_Package(3, 397380, 397390, 421770);
            Create_Package(4, 397440, 397450, 421780);
            Create_Package(5, 397500, 397510, 421790);
            Create_Package(6, 397560, 397570, 421800);
            Create_Package(7, 397620, 397630, 421810);
            Create_Package(8, 397680, 397690, 421820);
            Create_Package(9, 397740, 397750, 421830);
            Create_Package(10, 454430, 454440, 452690);
            Create_Package(11, 520460, 520470, 522700);
            Create_Package(12, 692460, 692470, 696520);
            Create_Package(13, 706850, 706860, 710910);
            Create_Package(14, 861530, 861540, 865540);
            Create_Package(15, 933820, 933830, 938380);
            Create_Package(16, 1162600, 1162610, 1171750);
            Create_Package(17, 1252700, 1252710, 1261780);

            //Dolmen Armor Set
            Create_Package(0, 381010, 381020, 414610);
            Create_Package(1, 381070, 381080, 414620);
            Create_Package(2, 381130, 381140, 414630);
            Create_Package(3, 381190, 381200, 414640);
            Create_Package(4, 381250, 381260, 414650);
            Create_Package(5, 381310, 381320, 414660);
            Create_Package(6, 381370, 381380, 414670);
            Create_Package(7, 381430, 381440, 414680);
            Create_Package(8, 381490, 381500, 414690);
            Create_Package(9, 381550, 381560, 414700);
            Create_Package(10, 452700, 452710, 452760);
            Create_Package(11, 518950, 518960, 522710);
            Create_Package(12, 690700, 690710, 696530);
            Create_Package(13, 705090, 705100, 710920);
            Create_Package(14, 859770, 859780, 865550);
            Create_Package(15, 930950, 930960, 938060);
            Create_Package(16, 1158570, 1158580, 1171360);
            Create_Package(17, 1248670, 1248680, 1261390);

            //Viking Armor Set
            Create_Package(0, 397800, 397810, 421840);
            Create_Package(1, 397860, 397870, 421850);
            Create_Package(2, 397920, 397930, 421860);
            Create_Package(3, 397980, 397990, 421870);
            Create_Package(4, 398040, 398050, 421880);
            Create_Package(5, 398100, 398110, 421890);
            Create_Package(6, 398160, 398170, 421900);
            Create_Package(7, 398220, 398230, 421910);
            Create_Package(8, 398280, 398290, 421920);
            Create_Package(9, 398340, 398350, 421930);
            Create_Package(10, 454500, 454510, 454560);
            Create_Package(11, 520520, 520530, 522940);
            Create_Package(12, 692520, 692530, 696760);
            Create_Package(13, 706910, 706920, 711150);
            Create_Package(14, 861590, 861600, 865770);
            Create_Package(15, 933880, 933890, 938390);
            Create_Package(16, 1162660, 1162670, 1171760);
            Create_Package(17, 1252760, 1252770, 1261790);


            //Fire Strike Armor Set
            Create_Package(0, 398400, 398410, 421940);
            Create_Package(1, 398460, 398470, 421950);
            Create_Package(2, 398520, 398530, 421960);
            Create_Package(3, 398580, 398590, 421970);
            Create_Package(4, 398640, 398650, 421980);
            Create_Package(5, 398700, 398710, 421990);
            Create_Package(6, 398760, 398770, 422000);
            Create_Package(7, 398820, 398830, 422010);
            Create_Package(8, 398880, 398890, 422020);
            Create_Package(9, 398940, 398950, 422030);
            Create_Package(10, 454570, 454580, 454630);
            Create_Package(11, 520580, 520590, 522950);
            Create_Package(12, 692580, 692590, 696770);
            Create_Package(13, 706970, 706980, 711160);
            Create_Package(14, 861650, 861660, 865780);
            Create_Package(15, 933940, 933950, 938400);
            Create_Package(16, 1162720, 1162730, 1171770);
            Create_Package(17, 1252820, 1252830, 1261800);


            //Traveler's Armor Set
            Create_Package(0, 381610, 381620, 414710);
            Create_Package(1, 381670, 381680, 414720);
            Create_Package(2, 381730, 381740, 414730);
            Create_Package(3, 381790, 381800, 414740);
            Create_Package(4, 381850, 381860, 414750);
            Create_Package(5, 381910, 381920, 414760);
            Create_Package(6, 381970, 381980, 414770);
            Create_Package(7, 382030, 382040, 414780);
            Create_Package(8, 382090, 382100, 000000);
            Create_Package(9, 382150, 382160, 414800);
            Create_Package(10, 452770, 452780, 452830);
            Create_Package(11, 519010, 519020, 522720);
            Create_Package(12, 690820, 690830, 696540);
            Create_Package(13, 705210, 705220, 710930);
            Create_Package(14, 859890, 859900, 865560);
            Create_Package(15, 931070, 931080, 938070);
            Create_Package(16, 1158690, 1158700, 1171370);
            Create_Package(17, 1248790, 1248800, 1261400);

            //Trooper's Armor Set
            Create_Package(0, 382210, 382220, 414810);
            Create_Package(1, 382270, 382280, 414830);
            Create_Package(2, 382330, 382340, 414850);
            Create_Package(3, 382390, 382400, 414870);
            Create_Package(4, 382450, 382460, 414890);
            Create_Package(5, 382510, 382520, 414910);
            Create_Package(6, 382570, 382580, 414930);
            Create_Package(7, 382630, 382640, 414950);
            Create_Package(8, 382690, 382700, 414970);
            Create_Package(9, 382750, 3382760, 414990);
            Create_Package(10, 452840, 452850, 452900);
            Create_Package(11, 519070, 519080, 522730);
            Create_Package(12, 690940, 690950, 696550);
            Create_Package(13, 705330, 705340, 710940);
            Create_Package(14, 860010, 860020, 865570);
            Create_Package(15, 931190, 931200, 938080);
            Create_Package(16, 1158810, 1158820, 1171380);
            Create_Package(17, 1248910, 1248920, 1261410);

            //Nazka Armor Set
            Create_Package(0, 399000, 399010, 422040);
            Create_Package(1, 399060, 399070, 422060);
            Create_Package(2, 399120, 399130, 422080);
            Create_Package(3, 399180, 399190, 422100);
            Create_Package(4, 399240, 399250, 422120);
            Create_Package(5, 399300, 399310, 422140);
            Create_Package(6, 399360, 399370, 422160);
            Create_Package(7, 399420, 399430, 422180);
            Create_Package(8, 399480, 399490, 422200);
            Create_Package(9, 399540, 399550, 422220);
            Create_Package(10, 454640, 454650, 454700);
            Create_Package(11, 520640, 520650, 522960);
            Create_Package(12, 692640, 692650, 696780);
            Create_Package(13, 707030, 707040, 711170);
            Create_Package(14, 861710, 861720, 865790);
            Create_Package(15, 934000, 934010, 938410);
            Create_Package(16, 1162780, 1162790, 1171780);
            Create_Package(17, 1252880, 1252890, 1261810);

            //Crystalline Armor Set
            Create_Package(0, 399600, 399610, 422240);
            Create_Package(1, 399670, 399680, 422260);
            Create_Package(2, 399740, 399750, 422280);
            Create_Package(3, 399810, 399820, 422300);
            Create_Package(4, 399880, 399890, 422320);
            Create_Package(5, 399950, 399960, 422340);
            Create_Package(6, 400020, 400030, 422360);
            Create_Package(7, 400090, 400100, 422380);
            Create_Package(8, 400160, 400170, 422400);
            Create_Package(9, 400230, 399550, 422420);
            Create_Package(10, 454710, 454720, 454780);
            Create_Package(11, 520700, 520710, 522970);
            Create_Package(12, 692700, 692710, 696790);
            Create_Package(13, 707090, 707100, 711180);
            Create_Package(14, 861770, 861780, 865800);
            Create_Package(15, 934070, 934080, 938420);
            Create_Package(16, 1162850, 1162860, 1171790);
            Create_Package(17, 1252950, 1252960, 1261820);

            //Righteous Guardian Armor Set
            Create_Package(0, 382810, 382820, 415010);
            Create_Package(1, 382880, 382890, 415030);
            Create_Package(2, 382950, 382960, 415050);
            Create_Package(3, 383020, 383030, 415070);
            Create_Package(4, 383090, 383100, 415090);
            Create_Package(5, 383160, 383170, 415110);
            Create_Package(6, 383230, 383240, 415130);
            Create_Package(7, 383300, 383310, 415150);
            Create_Package(8, 383370, 383380, 415170);
            Create_Package(9, 383440, 383450, 415190);
            Create_Package(10, 452910, 452920, 452980);
            Create_Package(11, 519130, 519140, 522740);
            Create_Package(12, 691060, 691070, 696560);
            Create_Package(13, 705450, 705460, 710950);
            Create_Package(14, 860130, 860140, 865580);
            Create_Package(15, 931310, 931320, 938090);
            Create_Package(16, 1158930, 1158940, 1171390);
            Create_Package(17, 1249030, 1249040, 1261420);

            //Monk Armor Set
            Create_Package(0, 383510, 383520, 436600);
            Create_Package(1, 383580, 383590, 436620);
            Create_Package(2, 383650, 383660, 436640);
            Create_Package(3, 383720, 383730, 436660);
            Create_Package(4, 383790, 383800, 436680);
            Create_Package(5, 383860, 383870, 436700);
            Create_Package(6, 383930, 383940, 436720);
            Create_Package(7, 384000, 384010, 436740);
            Create_Package(8, 384070, 384080, 436760);
            Create_Package(9, 384140, 384150, 436780);
            Create_Package(10, 384210, 384220, 000000);
            Create_Package(11, 452990, 453000, 456220);
            Create_Package(12, 519200, 519210, 523160);
            Create_Package(13, 691200, 691210, 696980);
            Create_Package(14, 705590, 705600, 710970);
            Create_Package(15, 860410, 860420, 711370);
            Create_Package(16, 860270, 860280, 865990);
            Create_Package(17, 931450, 931460, 938280);
            Create_Package(18, 1159070, 1159080, 1171650);
            

            //Absolute Power Armor Set
            Create_Package(0, 400300, 400310, 422440);
            Create_Package(1, 400370, 400380, 422460);
            Create_Package(2, 400440, 400450, 422480);
            Create_Package(3, 400510, 400520, 422500);
            Create_Package(4, 400580, 400590, 422520);
            Create_Package(5, 400650, 400660, 422540);
            Create_Package(6, 400720, 400730, 422560);
            Create_Package(7, 400790, 400800, 422580);
            Create_Package(8, 400860, 400870, 422600);
            Create_Package(9, 400930, 400940, 422620);
            Create_Package(10, 454790, 454800, 454860);
            Create_Package(11, 520770, 520780, 522980);
            Create_Package(12, 692770, 692780, 696800);
            Create_Package(13, 707160, 707170, 711190);
            Create_Package(14, 861840, 861850, 865810);
            Create_Package(15, 934140, 934150, 938430);
            Create_Package(16, 1162920, 1162930, 1171800);
            Create_Package(17, 1253020, 1253030, 1261830);
            
            //Highlander Armor Set
            Create_Package(0, 401070, 401080, 422650);
            Create_Package(1, 401140, 401150, 422680);
            Create_Package(2, 401210, 401220, 422710);
            Create_Package(3, 401280, 401290, 422740);
            Create_Package(4, 401350, 401360, 422770);
            Create_Package(5, 401420, 401430, 422800);
            Create_Package(6, 401490, 401500, 422830);
            Create_Package(7, 401560, 401570, 422860);
            Create_Package(8, 401630, 401640, 422890);
            Create_Package(9, 401700, 401710, 422920);
            Create_Package(10, 454870, 454880, 454940);
            Create_Package(11, 520840, 520850, 522990);
            Create_Package(12, 692840, 692850, 696810);
            Create_Package(13, 707230, 707240, 711200);
            Create_Package(14, 861910, 861920, 865820);
            Create_Package(15, 934210, 934220, 938440);
            Create_Package(16, 1162990, 1163000, 1171810);
            Create_Package(17, 1253090, 1253100, 1261840);

            //Raider Armor Set
            Create_Package(0, 384280, 384290, 415420);
            Create_Package(1, 384350, 384360, 415450);
            Create_Package(2, 384420, 384430, 415480);
            Create_Package(3, 384490, 384500, 415510);
            Create_Package(4, 384560, 384570, 415540);
            Create_Package(5, 384630, 384640, 415570);
            Create_Package(6, 384700, 384710, 415600);
            Create_Package(7, 384770, 384780, 415630);
            Create_Package(8, 384840, 384850, 415660);
            Create_Package(9, 384910, 384920, 415690);
            Create_Package(10, 384980, 384990, 415720);
            Create_Package(11, 453070, 453080, 453140);
            Create_Package(12, 519270, 519280, 522760);
            Create_Package(13, 691340, 691350, 696580);
            Create_Package(14, 705730, 705740, 710970);
            Create_Package(15, 860410, 860420, 865600);
            Create_Package(16, 931590, 931600, 938110);
            Create_Package(17, 1159210, 1159220, 1171410);
            Create_Package(18, 1249310, 1249320, 1261440);

            //Moonlight Armor Set
            Create_Package(0, 385050, 385060, 415730);
            Create_Package(1, 385120, 385130, 415760);
            Create_Package(2, 385190, 385200, 415790);
            Create_Package(3, 385260, 385270, 415820);
            Create_Package(4, 385330, 385340, 415850);
            Create_Package(5, 385400, 385410, 415880);
            Create_Package(6, 385470, 385480, 415910);
            Create_Package(7, 385540, 385550, 415940);
            Create_Package(8, 385610, 385620, 415970);
            Create_Package(9, 385680, 385690, 416000);
            Create_Package(10, 385750, 385760, 416030);
            Create_Package(11, 453150, 453160, 453220);
            Create_Package(12, 519340, 519350, 522770);
            Create_Package(13, 691410, 691420, 696590);
            Create_Package(14, 705800, 705810, 710980);
            Create_Package(15, 860480, 860490, 865610);
            Create_Package(16, 931660, 931670, 938120);
            Create_Package(17, 1159280, 1159290, 1171420);
            Create_Package(18, 1249380, 1249390, 1261450);

            //Egyptian God Armor Set
            Create_Package(0, 401770, 401780, 000000);
            Create_Package(1, 401840, 401850, 422990);
            Create_Package(2, 401910, 401920, 423020);
            Create_Package(3, 401980, 401990, 423060);
            Create_Package(4, 402050, 402060, 423080);
            Create_Package(5, 402120, 402130, 000000);
            Create_Package(6, 402190, 402200, 423140);
            Create_Package(7, 402260, 402270, 423180);
            Create_Package(8, 402330, 402340, 000000);
            Create_Package(9, 402400, 402410, 423230);
            Create_Package(10, 402470, 402480, 416030);
            Create_Package(11, 454950, 454960, 455020);
            Create_Package(12, 520910, 520920, 520920);
            Create_Package(13, 692910, 692920, 696590);
            Create_Package(14, 707300, 707310, 711210);
            Create_Package(15, 861980, 861990, 865830);
            Create_Package(16, 934280, 934290, 938450);
            Create_Package(17, 1163060, 1163070, 1171820);
            Create_Package(18, 1253160, 1253170, 1261850);

            //Scouter's Armor Set
            Create_Package(0, 385820, 385830, 416040);
            Create_Package(1, 385890, 385900, 416080);
            Create_Package(2, 385960, 385970, 416120);
            Create_Package(3, 386030, 386040, 416160);
            Create_Package(4, 386100, 386110, 416200);
            Create_Package(5, 386170, 386180, 416240);
            Create_Package(6, 386240, 386250, 416280);
            Create_Package(7, 386310, 386320, 416320);
            Create_Package(8, 386380, 386390, 416360);
            Create_Package(9, 386450, 386460, 416400);
            Create_Package(10, 386520, 386530, 416430);
            Create_Package(11, 453230, 453240, 453300);
            Create_Package(12, 519410, 519420, 522780);
            Create_Package(13, 691480, 691490, 696600);
            Create_Package(14, 705870, 705880, 710990);
            Create_Package(15, 860550, 860560, 865620);
            Create_Package(16, 931730, 931740, 938130);
            Create_Package(17, 1159350, 1159360, 1171430);
            Create_Package(18, 1249450, 1249460, 1261460);

            //Castle Lord Armor Set
            Create_Package(0, 402540, 402550, 423270);
            Create_Package(1, 402610, 402620, 423310);
            Create_Package(2, 402680, 402690, 423350);
            Create_Package(3, 402750, 402760, 423390);
            Create_Package(4, 402820, 402830, 423430);
            Create_Package(5, 402890, 402900, 423470);
            Create_Package(6, 402960, 402970, 423510);
            Create_Package(7, 403030, 403040, 423550);
            Create_Package(8, 403100, 403110, 423590);
            Create_Package(9, 403170, 403180, 423630);
            Create_Package(10, 403240, 403250, 423660);
            Create_Package(11, 455030, 455040, 518520);
            Create_Package(12, 520980, 520990, 523010);
            Create_Package(13, 692980, 692990, 696830);
            Create_Package(14, 707370, 707380, 711220);
            Create_Package(15, 862050, 862060, 865840);
            Create_Package(16, 934350, 934360, 938460);
            Create_Package(17, 1163130, 1163140, 1171830);
            Create_Package(18, 1253230, 1253240, 1261860);

           //Falcon Armor Set
            Create_Package(0, 386590, 386600, 416440);
            Create_Package(1, 386660, 386670, 416480);
            Create_Package(2, 386730, 386740, 416520);
            Create_Package(3, 386800, 386810, 416560);
            Create_Package(4, 386870, 386880, 416600);
            Create_Package(5, 386940, 386950, 416640);
            Create_Package(6, 387010, 387020, 416680);
            Create_Package(7, 387080, 387090, 416720);
            Create_Package(8, 387150, 387160, 416760);
            Create_Package(9, 387220, 387230, 416800);
            Create_Package(10, 387290, 387300, 416830);
            Create_Package(11, 453310, 453320, 453380);
            Create_Package(12, 519480, 519490, 522790);
            Create_Package(13, 691550, 691560, 696610);
            Create_Package(14, 705940, 705950, 711000);
            Create_Package(15, 860620, 860630, 865630);
            Create_Package(16, 931800, 931810, 938140);
            Create_Package(17, 1159420, 1159430, 1171440);
            Create_Package(18, 1249520, 1249530, 1261470);

            //Demonic Armor Set
            Create_Package(0, 403310, 403320, 423670);
            Create_Package(1, 403380, 403390, 423710);
            Create_Package(2, 403450, 403460, 423750);
            Create_Package(3, 403520, 403530, 423800);
            Create_Package(4, 403590, 403600, 423830);
            Create_Package(5, 403660, 403670, 423870);
            Create_Package(6, 403730, 403740, 423910);
            Create_Package(7, 403800, 403810, 423950);
            Create_Package(8, 403870, 403880, 423990);
            Create_Package(9, 403940, 403950, 424030);
            Create_Package(10, 404010, 404020, 424060);
            Create_Package(11, 455110, 455120, 455180);
            Create_Package(12, 521050, 521060, 523020);
            Create_Package(13, 693050, 693060, 696840);
            Create_Package(14, 707440, 707450, 711230);
            Create_Package(15, 862120, 862130, 865850);
            Create_Package(16, 934420, 934430, 938470);
            Create_Package(17, 1163200, 1163210, 1171840);
            Create_Package(18, 1253300, 1253310, 1261870);

            //Elite Beetle Armor Set
            Create_Package(0, 404080, 404090, 424070);
            Create_Package(1, 404150, 404160, 424110);
            Create_Package(2, 404220, 404230, 424150);
            Create_Package(3, 404290, 404300, 424190);
            Create_Package(4, 404360, 404370, 424230);
            Create_Package(5, 404430, 404440, 424270);
            Create_Package(6, 404500, 404510, 424310);
            Create_Package(7, 404570, 404580, 424350);
            Create_Package(8, 404640, 404650, 424390);
            Create_Package(9, 404710, 404720, 424430);
            Create_Package(10, 404780, 404790, 424460);
            Create_Package(11, 455190, 455200, 455260);
            Create_Package(12, 521120, 521130, 523030);
            Create_Package(13, 693120, 693130, 696850);
            Create_Package(14, 707510, 707520, 711240);
            Create_Package(15, 862190, 862200, 865860);
            Create_Package(16, 934490, 934500, 938480);
            Create_Package(17, 1163270, 1163280, 1171850);
            Create_Package(18, 1253370, 1253380, 1261880);

            //Pegasus Armor Set
            Create_Package(0, 387360, 387370, 416840);
            Create_Package(1, 387430, 387440, 416880);
            Create_Package(2, 387500, 387510, 416920);
            Create_Package(3, 387570, 387580, 416960);
            Create_Package(4, 387640, 387650, 417000);
            Create_Package(5, 387710, 387720, 417040);
            Create_Package(6, 387780, 387790, 417080);
            Create_Package(7, 387850, 387860, 417120);
            Create_Package(8, 387920, 387930, 417160);
            Create_Package(9, 387990, 388000, 417200);
            Create_Package(10, 388060, 388070, 417230);
            Create_Package(11, 453390, 453400, 453460);
            Create_Package(12, 519550, 519560, 522800);
            Create_Package(13, 691620, 691630, 696620);
            Create_Package(14, 706010, 706020, 711010);
            Create_Package(15, 860690, 860700, 865640);
            Create_Package(16, 931870, 931880, 938150);
            Create_Package(17, 1159490, 1159500, 1171450);
            Create_Package(18, 1249590, 1249600, 1261480);

            //Bull Armor Set
            Create_Package(0, 388130, 388140, 417240);
            Create_Package(1, 388200, 388210, 417280);
            Create_Package(2, 388270, 388280, 417320);
            Create_Package(3, 388340, 388350, 417360);
            Create_Package(4, 388410, 388420, 417400);
            Create_Package(5, 388480, 388490, 417440);
            Create_Package(6, 388550, 388560, 417480);
            Create_Package(7, 388620, 388630, 417520);
            Create_Package(8, 388690, 388700, 417560);
            Create_Package(9, 388760, 388770, 417600);
            Create_Package(10, 388830, 388840, 417630);
            Create_Package(11, 453470, 453480, 453540);
            Create_Package(12, 519620, 519630, 522810);
            Create_Package(13, 691690, 691700, 696630);
            Create_Package(14, 706080, 706090, 711020);
            Create_Package(15, 860760, 860770, 865650);
            Create_Package(16, 931940, 931950, 938160);
            Create_Package(17, 1159560, 1159570, 1171460);
            Create_Package(18, 1249660, 1249670, 1261490);

            //Tiger Spirit Armor Set
            Create_Package(0, 404850, 404860, 424470);
            Create_Package(1, 404920, 404930, 424510);
            Create_Package(2, 404990, 404990, 424550);
            Create_Package(3, 405060, 405070, 424590);
            Create_Package(4, 405130, 405140, 424630);
            Create_Package(5, 405200, 405210, 424670);
            Create_Package(6, 405270, 405270, 424710);
            Create_Package(7, 405340, 405350, 424750);
            Create_Package(8, 405410, 405420, 424790);
            Create_Package(9, 405480, 405490, 424830);
            Create_Package(10, 405550, 405560, 424860);
            Create_Package(11, 455270, 455280, 455340);
            Create_Package(12, 521190, 521200, 523040);
            Create_Package(13, 693190, 693200, 696860);
            Create_Package(14, 707580, 707590, 711250);
            Create_Package(15, 862260, 862270, 865870);
            Create_Package(16, 934560, 934570, 938490);
            Create_Package(17, 1163340, 1163350, 1171860);
            Create_Package(18, 1253440, 1253450, 1261890);

            //Felis Armor Set
            Create_Package(0, 405620, 405630, 424870);
            Create_Package(1, 405690, 405700, 424910);
            Create_Package(2, 405760, 405770, 424950);
            Create_Package(3, 405830, 405840, 424990);
            Create_Package(4, 405900, 405910, 425030);
            Create_Package(5, 405970, 405980, 425070);
            Create_Package(6, 406040, 406050, 425110);
            Create_Package(7, 406110, 406120, 425150);
            Create_Package(8, 406180, 406190, 425190);
            Create_Package(9, 406250, 406260, 425230);
            Create_Package(10, 406320, 406330, 425260);
            Create_Package(11, 455350, 455360, 455420);
            Create_Package(12, 521260, 521270, 523050);
            Create_Package(13, 693260, 693270, 696870);
            Create_Package(14, 707650, 707660, 711260);
            Create_Package(15, 862330, 862340, 865880);
            Create_Package(16, 934630, 934640, 938500);
            Create_Package(17, 1163410, 1163420, 1171870);
            Create_Package(18, 1253510, 1253520, 1261900);

            //Dragon Armor Set
            Create_Package(0, 388900, 388910, 417640);
            Create_Package(1, 388970, 388980, 417680);
            Create_Package(2, 389040, 389050, 417720);
            Create_Package(3, 389110, 389120, 417760);
            Create_Package(4, 389180, 389190, 417800);
            Create_Package(5, 389250, 389260, 417840);
            Create_Package(6, 389320, 389330, 417880);
            Create_Package(7, 389390, 389400, 417920);
            Create_Package(8, 389460, 389470, 417960);
            Create_Package(9, 389530, 389540, 418000);
            Create_Package(10, 389600, 389610, 418030);
            Create_Package(11, 453550, 453560, 453620);
            Create_Package(12, 519690, 519700, 522820);
            Create_Package(13, 691760, 691770, 696640);
            Create_Package(14, 706150, 706160, 711030);
            Create_Package(15, 860830, 860840, 865660);
            Create_Package(16, 932010, 932020, 938170);
            Create_Package(17, 1159630, 1159640, 1171470);
            Create_Package(18, 1249730, 1249740, 1261500);

            //Holy Black Armor Set
            Create_Package(0, 406390, 406400, 425270);
            Create_Package(1, 406460, 406470, 425310);
            Create_Package(2, 406530, 406540, 425350);
            Create_Package(3, 406600, 406610, 425390);
            Create_Package(4, 406670, 406680, 425430);
            Create_Package(5, 406740, 406750, 425470);
            Create_Package(6, 406810, 406820, 425510);
            Create_Package(7, 406880, 406890, 425550);
            Create_Package(8, 406950, 406960, 425590);
            Create_Package(9, 407020, 407030, 425630);
            Create_Package(10, 407090, 407100, 425660);
            Create_Package(11, 455430, 455440, 455500);
            Create_Package(12, 521330, 521340, 523060);
            Create_Package(13, 693330, 693340, 696880);
            Create_Package(14, 707720, 707730, 711270);
            Create_Package(15, 862400, 862410, 865890);
            Create_Package(16, 934700, 934710, 938510);
            Create_Package(17, 1163480, 1163490, 1171880);
            Create_Package(18, 1253580, 1253590, 1261910);

            //Celestial Armor Set
            Create_Package(0, 389670, 389680, 418040);
            Create_Package(1, 389740, 389750, 418080);
            Create_Package(2, 389810, 389820, 418120);
            Create_Package(3, 389880, 389890, 418170);
            Create_Package(4, 389950, 389960, 418200);
            Create_Package(5, 390020, 390030, 418240);
            Create_Package(6, 390090, 390100, 418280);
            Create_Package(7, 390160, 390170, 418320);
            Create_Package(8, 390230, 390240, 418360);
            Create_Package(9, 390300, 390310, 418400);
            Create_Package(10, 390370, 390380, 418430);
            Create_Package(11, 453630, 453640, 453700);
            Create_Package(12, 519760, 519770, 522830);
            Create_Package(13, 691830, 691840, 696650);
            Create_Package(14, 706220, 706230, 711040);
            Create_Package(15, 860900, 860910, 865670);
            Create_Package(16, 932080, 932090, 938180);
            Create_Package(17, 1159700, 1159710, 1171480);
            Create_Package(18, 1249800, 1249810, 1261510);

            //Peryton's Armor Set
            Create_Package(0, 407160, 407170, 425670);
            Create_Package(1, 407230, 407240, 425710);
            Create_Package(2, 407300, 407310, 425750);
            Create_Package(3, 407370, 407380, 425790);
            Create_Package(4, 407440, 407450, 425830);
            Create_Package(5, 407510, 407520, 425870);
            Create_Package(6, 407580, 407590, 425910);
            Create_Package(7, 407650, 407660, 425950);
            Create_Package(8, 407720, 407730, 425990);
            Create_Package(9, 407790, 407800, 426030);
            Create_Package(10, 407860, 407870, 426060);
            Create_Package(11, 455510, 455520, 455580);
            Create_Package(12, 521400, 521410, 523070);
            Create_Package(13, 693400, 693410, 696890);
            Create_Package(14, 707790, 707800, 711280);
            Create_Package(15, 862470, 862480, 865900);
            Create_Package(16, 934770, 934780, 938520);
            Create_Package(17, 1163550, 1163560, 1171890);
            Create_Package(18, 1253650, 1253660, 1261920);

            //Meister Clan Armor Set
            Create_Package(0, 390440, 390450, 418440);
            Create_Package(1, 390510, 390520, 418480);
            Create_Package(2, 390580, 390590, 418520);
            Create_Package(3, 390650, 390660, 418560);
            Create_Package(4, 390720, 390730, 418600);
            Create_Package(5, 390790, 390800, 418640);
            Create_Package(6, 390860, 390870, 418680);
            Create_Package(7, 390930, 390940, 418720);
            Create_Package(8, 391000, 391010, 418760);
            Create_Package(9, 391070, 391080, 418800);
            Create_Package(10, 391140, 391150, 418830);
            Create_Package(11, 453710, 453720, 453780);
            Create_Package(12, 519830, 519840, 522840);
            Create_Package(13, 691900, 691910, 696660);
            Create_Package(14, 706290, 706300, 711050);
            Create_Package(15, 860970, 860980, 865680);
            Create_Package(16, 932150, 932160, 938190);
            Create_Package(17, 1159770, 1159780, 1171490);
            Create_Package(18, 1249870, 1249880, 1261520);

            //Grand Chase Armor Set
            Create_Package(0, 391210, 391220, 418840);
            Create_Package(1, 391280, 391290, 418880);
            Create_Package(2, 391350, 391360, 418920);
            Create_Package(3, 391420, 391430, 418960);
            Create_Package(4, 391490, 391500, 419000);
            Create_Package(5, 391560, 391570, 419040);
            Create_Package(6, 391630, 391640, 419080);
            Create_Package(7, 391700, 391710, 419120);
            Create_Package(8, 391770, 391780, 419160);
            Create_Package(9, 391840, 391850, 419200);
            Create_Package(10, 391910, 391920, 419230);
            Create_Package(11, 453790, 453800, 453860);
            Create_Package(12, 519900, 519910, 522850);
            Create_Package(13, 691970, 691980, 696670);
            Create_Package(14, 706360, 706370, 711060);
            Create_Package(15, 861040, 861050, 865690);
            Create_Package(16, 932220, 932230, 938200);
            Create_Package(17, 1159840, 1159850, 1171500);
            Create_Package(18, 1249940, 1249950, 1261530);

            //Crusader Armor Set
            Create_Package(0, 407930, 407940, 426070);
            Create_Package(1, 408000, 408010, 426110);
            Create_Package(2, 408070, 408080, 426150);
            Create_Package(3, 408140, 408150, 426190);
            Create_Package(4, 408210, 408220, 426230);
            Create_Package(5, 408280, 408290, 426270);
            Create_Package(6, 408350, 408360, 426310);
            Create_Package(7, 408420, 408430, 426350);
            Create_Package(8, 408490, 408500, 426390);
            Create_Package(9, 408560, 408570, 426430);
            Create_Package(10, 408630, 408640, 000000);
            Create_Package(11, 455590, 455600, 455660);
            Create_Package(12, 521470, 521480, 523080);
            Create_Package(13, 693470, 693480, 696900);
            Create_Package(14, 707860, 707870, 711290);
            Create_Package(15, 862540, 862550, 865910);
            Create_Package(16, 934840, 934850, 938530);
            Create_Package(17, 1163620, 1163630, 1171900);
            Create_Package(18, 1253720, 1253730, 1261930);

            //Ascalon Armor Set
            Create_Package(0, 408700, 408710, 426470);
            Create_Package(1, 408770, 408780, 426510);
            Create_Package(2, 408840, 408850, 426550);
            Create_Package(3, 408910, 408920, 426590);
            Create_Package(4, 408980, 408990, 426630);
            Create_Package(5, 409050, 409060, 426670);
            Create_Package(6, 409120, 409130, 426710);
            Create_Package(7, 409190, 409200, 426750);
            Create_Package(8, 409260, 409270, 426790);
            Create_Package(9, 409330, 409340, 426830);
            Create_Package(10, 409400, 409410, 426860);
            Create_Package(11, 455670, 455680, 455740);
            Create_Package(12, 521540, 521550, 523090);
            Create_Package(13, 693540, 693550, 696910);
            Create_Package(14, 707930, 707940, 711300);
            Create_Package(15, 862610, 862620, 865920);
            Create_Package(16, 934910, 934920, 938540);
            Create_Package(17, 1163690, 1163700, 1171910);
            Create_Package(18, 1253790, 1253800, 1261940);

            //Valkyrie Armor Set
            Create_Package(0, 391980, 391990, 419240);
            Create_Package(1, 392050, 392060, 419280);
            Create_Package(2, 392120, 392130, 419320);
            Create_Package(3, 392190, 392200, 419360);
            Create_Package(4, 392260, 392270, 419400);
            Create_Package(5, 392330, 392340, 419440);
            Create_Package(6, 392400, 392410, 419480);
            Create_Package(7, 392470, 392480, 419520);
            Create_Package(8, 392540, 392550, 419560);
            Create_Package(9, 392610, 392620, 419600);
            Create_Package(10, 392680, 392690, 419630);
            Create_Package(11, 453870, 453880, 453940);
            Create_Package(12, 519970, 519980, 522860);
            Create_Package(13, 692040, 692050, 696680);
            Create_Package(14, 706430, 706440, 711070);
            Create_Package(15, 861110, 861120, 865700);
            Create_Package(16, 932290, 932300, 938210);
            Create_Package(17, 1163690, 1159920, 1171510);
            Create_Package(18, 1250010, 1250020, 1261540);

            //Gabriel Musketeer Armor Set
            Create_Package(0, 392750, 392760, 419640);
            Create_Package(1, 392820, 392830, 419680);
            Create_Package(2, 392890, 392900, 419720);
            Create_Package(3, 392960, 392970, 419760);
            Create_Package(4, 393030, 393040, 419800);
            Create_Package(5, 393100, 393110, 419840);
            Create_Package(6, 393170, 393180, 419880);
            Create_Package(7, 393240, 393250, 419920);
            Create_Package(8, 393310, 393320, 419960);
            Create_Package(9, 393380, 393390, 420000);
            Create_Package(10, 393450, 393460, 420030);
            Create_Package(11, 453950, 453960, 454020);
            Create_Package(12, 520040, 520050, 522870);
            Create_Package(13, 692110, 692120, 696690);
            Create_Package(14, 706500, 706510, 711080);
            Create_Package(15, 861180, 861190, 865710);
            Create_Package(16, 932360, 932370, 938220);
            Create_Package(17, 1159980, 1159920, 1171520);
            Create_Package(18, 1250080, 1250090, 1261550);

            //Captain Pilot Armor Set
            Create_Package(0, 409470, 409480, 426870);
            Create_Package(1, 409540, 409550, 426910);
            Create_Package(2, 409610, 409620, 426950);
            Create_Package(3, 409680, 409690, 426990);
            Create_Package(4, 409750, 409760, 427030);
            Create_Package(5, 409820, 409830, 427070);
            Create_Package(6, 409890, 409900, 427110);
            Create_Package(7, 409960, 409970, 427150);
            Create_Package(8, 410030, 410040, 427190);
            Create_Package(9, 410100, 410110, 427230);
            Create_Package(10, 410170, 410180, 428060);
            Create_Package(11, 455750, 455760, 455820);
            Create_Package(12, 521610, 521620, 523100);
            Create_Package(13, 693610, 693620, 696920);
            Create_Package(14, 708000, 708010, 711310);
            Create_Package(15, 862680, 862690, 865930);
            Create_Package(16, 934980, 934990, 938550);
            Create_Package(17, 1163760, 1163770, 1171920);
            Create_Package(18, 1253860, 1253870, 1261950);

            //Angelic White Armor Set
            Create_Package(0, 410240, 410250, 427270);
            Create_Package(1, 410310, 410320, 427310);
            Create_Package(2, 410380, 410390, 427350);
            Create_Package(3, 410450, 410460, 427390);
            Create_Package(4, 410520, 410530, 427430);
            Create_Package(5, 410590, 410600, 427470);
            Create_Package(6, 410660, 410670, 427510);
            Create_Package(7, 410730, 410740, 427550);
            Create_Package(8, 410800, 410810, 427590);
            Create_Package(9, 410870, 410880, 427630);
            Create_Package(10, 410940, 410950, 427660);
            Create_Package(11, 455830, 455840, 455900);
            Create_Package(12, 521680, 521690, 523110);
            Create_Package(13, 693680, 693690, 696930);
            Create_Package(14, 708070, 708080, 711320);
            Create_Package(15, 862750, 862760, 865940);
            Create_Package(16, 935050, 935060, 938560);
            Create_Package(17, 1163830, 1163840, 1171930);
            Create_Package(18, 1253930, 1253940, 1261960);

            //Iron Mask Armor Set
            Create_Package(0, 393520, 393530, 420040);
            Create_Package(1, 393590, 393600, 420080);
            Create_Package(2, 393660, 393670, 420120);
            Create_Package(3, 393730, 393740, 420160);
            Create_Package(4, 393800, 393810, 420200);
            Create_Package(5, 393870, 393880, 420240);
            Create_Package(6, 393940, 393950, 420280);
            Create_Package(7, 394010, 394020, 420320);
            Create_Package(8, 394080, 394090, 420360);
            Create_Package(9, 394150, 394160, 420400);
            Create_Package(10, 394220, 394230, 420430);
            Create_Package(11, 454030, 454040, 454100);
            Create_Package(12, 520110, 520120, 522880);
            Create_Package(13, 692180, 692190, 696700);
            Create_Package(14, 706570, 706580, 711090);
            Create_Package(15, 861250, 861260, 865720);
            Create_Package(16, 932430, 932440, 938230);
            Create_Package(17, 1160050, 1160060, 1171530);
            Create_Package(18, 1250150, 1250160, 1261560);

            //General's Armor Set
            Create_Package(0, 394290, 394300, 420440);
            Create_Package(1, 394360, 394370, 420480);
            Create_Package(2, 394430, 394440, 420520);
            Create_Package(3, 394500, 394510, 420560);
            Create_Package(4, 394570, 394580, 420600);
            Create_Package(5, 394640, 394650, 420640);
            Create_Package(6, 394710, 394720, 420680);
            Create_Package(7, 394780, 394790, 420720);
            Create_Package(8, 394850, 394860, 420760);
            Create_Package(9, 394920, 394930, 420800);
            Create_Package(10, 394990, 395000, 420830);
            Create_Package(11, 454110, 454120, 454180);
            Create_Package(12, 520180, 520190, 522890);
            Create_Package(13, 692250, 692260, 696710);
            Create_Package(14, 706640, 706650, 711100);
            Create_Package(15, 861320, 861330, 865730);
            Create_Package(16, 932500, 932510, 938240);
            Create_Package(17, 1160120, 1160130, 1171540);
            Create_Package(18, 1250220, 1250230, 1261570);

            //Noble's Armor Set
            Create_Package(0, 411010, 411020, 427670);
            Create_Package(1, 411080, 411090, 427710);
            Create_Package(2, 411150, 411160, 427750);
            Create_Package(3, 411220, 411230, 427790);
            Create_Package(4, 411290, 411300, 427830);
            Create_Package(5, 411360, 411370, 427870);
            Create_Package(6, 411430, 411440, 427910);
            Create_Package(7, 411500, 411510, 427950);
            Create_Package(8, 411570, 411580, 427990);
            Create_Package(9, 411640, 411650, 428030);
            Create_Package(10, 411710, 411720, 000000);
            Create_Package(11, 455910, 455920, 455980);
            Create_Package(12, 521750, 521760, 523120);
            Create_Package(13, 693750, 693760, 696940);
            Create_Package(14, 708140, 708150, 711330);
            Create_Package(15, 862820, 862830, 865950);
            Create_Package(16, 935120, 935130, 938570);
            Create_Package(17, 1163900, 1163910, 1171940);
            Create_Package(18, 1254000, 1254010, 1261970);

            //Baldr Armor Set
            Create_Package(0, 411780, 411790, 428070);
            Create_Package(1, 411850, 411860, 428110);
            Create_Package(2, 411920, 411930, 428150);
            Create_Package(3, 411990, 412000, 428190);
            Create_Package(4, 412060, 412070, 428230);
            Create_Package(5, 412130, 412140, 428270);
            Create_Package(6, 412200, 412210, 428310);
            Create_Package(7, 412270, 412280, 428350);
            Create_Package(8, 412340, 412350, 428390);
            Create_Package(9, 412410, 412420, 428430);
            Create_Package(10, 412480, 412490, 428460);
            Create_Package(11, 455990, 456000, 456060);
            Create_Package(12, 521820, 521830, 523130);
            Create_Package(13, 693820, 693830, 696950);
            Create_Package(14, 708210, 708220, 711340);
            Create_Package(15, 862890, 862900, 865960);
            Create_Package(16, 935190, 935200, 938580);
            Create_Package(17, 1163970, 1163980, 1171950);
            Create_Package(18, 1254070, 1254080, 1261980);

            //Cerberus
            Create_Package(0, 412550, 412560, 428470);
            Create_Package(1, 412620, 412630, 428510);
            Create_Package(2, 412690, 412700, 428550);
            Create_Package(3, 412760, 412770, 428590);
            Create_Package(4, 412830, 412840, 428630);
            Create_Package(5, 412900, 412910, 428670);
            Create_Package(6, 412970, 412980, 428710);
            Create_Package(7, 413040, 413050, 428750);
            Create_Package(8, 413110, 413120, 428790);
            Create_Package(9, 413180, 413190, 428830);
            Create_Package(10, 413250, 413260, 428860);
            Create_Package(11, 456070, 456080, 456140);
            Create_Package(12, 521890, 521900, 523140);
            Create_Package(13, 693890, 693900, 696960);
            Create_Package(14, 708280, 708290, 711350);
            Create_Package(15, 862960, 862970, 865970);
            Create_Package(16, 935330, 935340, 938590);
            Create_Package(17, 1164110, 1164120, 1172010);
            Create_Package(18, 1254210, 1254220, 1262040);

            //Fenrir
            Create_Package(0, 526060, 526070, 000000);
            Create_Package(1, 526130, 526140, 000000);
            Create_Package(2, 526200, 526210, 000000);
            Create_Package(3, 526270, 526280, 000000);
            Create_Package(4, 526340, 526350, 000000);
            Create_Package(5, 526410, 526420, 000000);
            Create_Package(6, 526480, 526490, 000000);
            Create_Package(7, 526550, 526560, 000000);
            Create_Package(8, 526620, 526630, 000000);
            Create_Package(9, 526690, 526700, 000000);
            Create_Package(10, 526760, 526770, 000000);
            Create_Package(11, 526830, 526840, 000000);
            Create_Package(12, 526900, 526910, 000000);
            Create_Package(13, 694750, 694760, 000000);
            Create_Package(14, 709140, 709150, 000000);
            Create_Package(15, 863820, 863830, 000000);
            Create_Package(16, 935260, 935270, 000000);
            Create_Package(17, 1164040, 1164050, 0000000);
            Create_Package(18, 1254140, 1254150, 0000000);
           
            //Perfection
            Create_Package(0, 400300, 400310, 000000);
            Create_Package(1, 400370, 400380, 000000);
            Create_Package(2, 400440, 400450, 000000);
            Create_Package(3, 400510, 400520, 000000);
            Create_Package(4, 400580, 400590, 000000);
            Create_Package(5, 400650, 400660, 000000);
            Create_Package(6, 400720, 400730, 000000);
            Create_Package(7, 400790, 400800, 000000);
            Create_Package(8, 400860, 400870, 000000);
            Create_Package(9, 400930, 400940, 000000);
            Create_Package(10, 000000, 000000, 000000);
            Create_Package(11, 454790, 454800, 000000);
            Create_Package(12, 520770, 520780, 000000);
            Create_Package(13, 692770, 692780, 000000);
            Create_Package(14, 707160, 707170, 000000);
            Create_Package(15, 861840, 861850, 000000);
            Create_Package(16, 934140, 934150, 000000);
            Create_Package(17, 1162920, 1162930, 0000000);
            Create_Package(18, 1253020, 1253030, 0000000);

            //Order
            Create_Package(0, 1196390, 1196400, 1197650);
            Create_Package(1, 1196460, 1196470, 1197690);
            Create_Package(2, 1196530, 1196540, 1197730);
            Create_Package(3, 1196600, 1196610, 1197770);
            Create_Package(4, 1196670, 1196680, 1197810);
            Create_Package(5, 1196740, 1196750, 1197850);
            Create_Package(6, 1196810, 1196820, 1197890);
            Create_Package(7, 1196880, 1196890, 1197930);
            Create_Package(8, 1196950, 1196960, 1197970);
            Create_Package(9, 1197020, 1197030, 1198010);
            Create_Package(10, 1197090, 1197100, 1198050);
            Create_Package(11, 1197160, 1197170, 1198060);
            Create_Package(12, 1197230, 1197240, 1198070);
            Create_Package(13, 1197300, 1197310, 1198080);
            Create_Package(14, 1197370, 1197380, 1198090);
            Create_Package(15, 1197440, 1197450, 1198100);
            Create_Package(16, 1197510, 1197520, 1198110);
            Create_Package(17, 1197580, 1197590, 1198120);
            Create_Package(18, 1276560, 1276570, 1276630);