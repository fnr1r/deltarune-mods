// jevilhint v1 by fnrir
//
// Adds a Pirouette description and turn indicator.
//
// Credits to this guide:
// https://steamcommunity.com/sharedfiles/filedetails/?id=3504588287&l=english
//
// License: MIT
//
// TODO:
// - add proper language support
// - (maybe) only showing the new description after 2 losses
// - (maybe) add scrolling to fit longer descriptions

EnsureDataLoaded();

var displayName = Data?.GeneralInfo?.DisplayName?.Content;

if (displayName != "DELTARUNE Chapter 1")
{
    ScriptError($"Cowardly refusing to modify '{displayName}'");
    return;
}

CodeImportGroup importGroup = new(Data)
{
    ThrowOnNoOpFindReplace = true
};

importGroup.QueueReplace("gml_GlobalScript_zzz_mod_jevilhint", """
function zzz_mod_jevilhint_turn_hook()
{
    var chaosdance_x;
    with (global.monsterinstance[0])
    {
        chaosdance_x = chaosdance;
    }
    global.actname[0][3] = string("[[ TURN {0} ]]", chaosdance_x + 1);
    var pir_new_desc;
    switch (chaosdance_x)
    {
        case 0:
            pir_new_desc = "Nothing#(sound)";
            break;
        case 1:
            pir_new_desc = "Rakunda#on Jevil";
            break;
        case 2:
            pir_new_desc = "Sukunda#on party";
            break;
        case 3:
            pir_new_desc = "Rakukaja#on party";
            break;
        case 4:
            pir_new_desc = "Nothing#(bird)";
            break;
        case 5:
            pir_new_desc = "Heal#random ally";
            break;
        case 6:
            pir_new_desc = "Swap MAXHP#on party";
            break;
        case 7:
            pir_new_desc = "Tarukaja#on Jevil";
            break;
        case 8:
            pir_new_desc = "Heal#party";
            break;
        default:
            pir_new_desc = "wat?";
    }
    global.actdesc[0][1] = pir_new_desc;
}
""");

const string ON_TURN_BEGIN_HOOK = """
if (global.monstertype[0] == 20)
{
    zzz_mod_jevilhint_turn_hook();
}
""";
const string ON_TURN_BEGIN_HOOK_POINT = """
if (global.myfight == 0)
{
if (global.bmenuno == 0)
{
""";

importGroup.QueueTrimmedLinesFindReplace(
    "gml_Object_obj_battlecontroller_Step_0",
    ON_TURN_BEGIN_HOOK_POINT,
    ON_TURN_BEGIN_HOOK_POINT + ON_TURN_BEGIN_HOOK
);

importGroup.Import();
