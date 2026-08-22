// TV World plays in battles (but in C#) V1 by fnrir
//
// based on https://github.com/thej01/DRTVWorldInBattles/
// https://gamebanana.com/mods/613042
//
// The license is MIT, as with the original.

EnsureDataLoaded();

var displayName = Data?.GeneralInfo?.DisplayName?.Content;

if (displayName != "DELTARUNE Chapter 3")
{
    ScriptError($"Cowardly refusing to modify '{displayName}'");
    return;
}

CodeImportGroup importGroup = new(Data)
{
    ThrowOnNoOpFindReplace = true
};

void QueueFindAdd(string codeEntryName, string search, string addition)
{
    importGroup.QueueFindReplace(codeEntryName, search, search + addition);
}

void QueueFindAddBefore(string codeEntryName, string search, string addition)
{
    importGroup.QueueFindReplace(codeEntryName, search, addition + search);
}

importGroup.QueueReplace("gml_GlobalScript_scr_musicmod", """
function scr_musicmod_init()
{
    global.mus_mod_version = 5
    global.mus_mod_version_string = "v5"
    global.tvworld_mus_persist = true

    // dont continue music if encounter index is any of these
    global.mus_mod_ignore_encounters =
    [
        // Watercooler
        139,
        // Moonwarmer???
        140,
    ]

    // dont continue music if room index is any of these
    global.mus_mod_ignore_rooms =
    [
        room_dw_teevie_chef,
        room_dw_b3bs_watercooler,
        room_dw_teevie_watercooler,
        room_dw_b3bs_zapper_b,
        room_dw_ranking_c,
    ]
}

function scr_musicmod_enable_batmusic()
{
    global.flag[9] = 1
}

function scr_musicmod_disable_batmusic()
{
    global.flag[9] = 2
}

function scr_musicmod_current_song_name(song)
{
    for (var i = 0; i < instance_number(obj_astream); ++i;)
    {
        var a_stream = instance_find(obj_astream, i);
        if (a_stream.mystream == global.currentsong[0])
            return a_stream.songname;
    }

    return "";
}

function scr_musicmod_volume(volume = 1, duration = 1)
{
    if (global.flag[9] == 2)
        snd_volume(global.currentsong[1], volume, duration);
    else
        snd_volume(global.batmusic[1], volume, duration);
}

function scr_musicmod_pause_batmusic()
{
    if (global.flag[9] == 2)
        audio_pause_sound(global.currentsong[1]);
    else
        audio_pause_sound(global.batmusic[1]);
}

function scr_musicmod_resume_batmusic()
{
    if (global.flag[9] == 2)
        audio_resume_sound(global.currentsong[1]);
    else
        audio_resume_sound(global.batmusic[1]);
}

function scr_musicmod_batmusic_is_paused()
{
    if (global.flag[9] == 2)
        return audio_is_paused(global.currentsong[1]);
    else
        return audio_is_paused(global.batmusic[1]);
}

// do not use this
function scr_musicmod_is_song_playing()
{
    var msg = "do not use this"
    return false;
}

function scr_musicmod_zapper_volumeup()
{
    scr_musicmod_volume(1.4)
}

function scr_musicmod_zapper_volumedown()
{
    scr_musicmod_volume(1)
}

function scr_array_contains(arr, find)
{
    for (var i = 0; i < array_length(arr); i++)
    {
        if (arr[i] == find)
            return true;
    }

    return false;
}

function scr_musicmod_on_battle()
{
    if scr_array_contains(global.mus_mod_ignore_rooms, room)
        return;

    if scr_array_contains(global.mus_mod_ignore_encounters, global.encounterno)
        return;

    if (global.tvworld_mus_persist)
    {
        if (scr_musicmod_current_song_name() == "tv_world.ogg")
            scr_musicmod_disable_batmusic()
    }
}
""");

QueueFindAdd("gml_GlobalScript_scr_gamestart", "global.cinstance[2] = 48548454648694649;", "scr_musicmod_init();");

QueueFindAdd("gml_GlobalScript_scr_battle", "global.encounterno = arg0;", "scr_musicmod_on_battle();");
QueueFindAdd("gml_Object_obj_encounterbasic_Create_0", "global.interact = 2;", "scr_musicmod_on_battle();");
QueueFindAdd("gml_Object_obj_encounterbasic_Step_0", "if (fightcon == 1)\n{", "scr_musicmod_on_battle();");
QueueFindAdd("gml_Object_obj_testoverworldenemy_Other_10", "global.flag[9] = 1;", "scr_musicmod_on_battle();");

importGroup.QueueAppend("gml_Object_obj_endbattle_Create_0", """
if (global.flag[9] == 2)
{
    if (audio_is_paused(global.currentsong[1]))
    {
        audio_resume_sound(global.currentsong[1]);
        audio_sound_gain(global.currentsong[1], 0, 0);
        snd_volume(global.currentsong[1], 1, 1.3);
    }
    else
    {
        snd_volume(global.currentsong[1], 1, 1);
    }
}
""");
QueueFindAddBefore("gml_Object_obj_endbattle_Alarm_0", "\ninstance_destroy();", "scr_musicmod_enable_batmusic();");

importGroup.QueueFindReplace("gml_Object_obj_tvturnoff_manager_Create_0", "if (audio_is_paused(global.batmusic[1]))", "if (scr_musicmod_batmusic_is_paused())");
importGroup.QueueFindReplace("gml_Object_obj_tvturnoff_manager_Draw_0", "audio_pause_sound(global.batmusic[1]);", "scr_musicmod_pause_batmusic();");
importGroup.QueueFindReplace("gml_Object_obj_tvturnoff_manager_Draw_0", "audio_resume_sound(global.batmusic[1]);", "scr_musicmod_resume_batmusic();");
importGroup.QueueFindReplace("gml_Object_obj_tvturnoff_manager_Other_10", "audio_pause_sound(global.batmusic[1]);", "scr_musicmod_pause_batmusic();");
importGroup.QueueFindReplace("gml_Object_obj_tvturnoff_manager_Other_10", "audio_resume_sound(global.batmusic[1]);", "scr_musicmod_resume_batmusic();");
importGroup.QueueFindReplace("gml_Object_obj_zapper_enemy_Step_0", "snd_volume(global.batmusic[1], 1, 1);", "scr_musicmod_volume(1);");
importGroup.QueueFindReplace("gml_Object_obj_zapper_enemy_Step_0", "audio_resume_sound(global.batmusic[1]);", "scr_musicmod_resume_batmusic();");
importGroup.QueueFindReplace("gml_Object_obj_zapper_enemy_Step_0", "snd_volume(global.batmusic[1], 1.4, 1);", "scr_musicmod_volume(1.4);");
importGroup.QueueFindReplace("gml_Object_obj_zapper_enemy_Step_0", "audio_pause_sound(global.batmusic[1]);", "scr_musicmod_pause_batmusic();");

importGroup.Import();
