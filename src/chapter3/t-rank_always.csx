// T-Rank Always (but in C#) V1 by fnrir
//
// my first attempt at making a mod for DELTARUNE.
// based on https://gamebanana.com/mods/602299
//
// The license is MIT. Go wild.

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

const string FILE = "gml_Object_obj_round_evaluation_Draw_0";
const string BASE_MATCH = @"if (.+)
\s+{
\s+lettergrade = _tlet;
\s+gradenumber = 5;
\s+}";
const string BASE_REPLACE = "lettergrade = _tlet; gradenumber = 5;";
const string CLEANUP_MATCH = @"if \(currentgradetotal <= \d+ && currentgradetotal > \d+\)
\s+{
\s+lettergrade = \S+;
\s+gradenumber = \d+;
\s+}";

importGroup.QueueRegexFindReplace(FILE, BASE_MATCH, BASE_REPLACE);
importGroup.QueueRegexFindReplace(FILE, CLEANUP_MATCH, "");

importGroup.Import();
