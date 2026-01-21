namespace Dal;
using System;
using System.Runtime.CompilerServices;

internal static class Config
{
    // --- שמות קבצים ---
   
    internal const string s_data_config_xml = "data-config.xml";
    internal const string s_couriers_xml = "couriers.xml";
    internal const string s_orders_xml = "orders.xml";
    // DalXml/Config.cs
    internal const string s_deliverys_xml = "deliverys.xml";


    internal const int startOrderId = 1000;
    internal const int startDeliveryId = 10000;


    // תוסיף לי [MethodImpl(MethodImplOptions.Synchronized)] מעל כל אחד מהGET והSET

    internal static int NextOrderId
    {
        [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId");
        [MethodImpl(MethodImplOptions.Synchronized)]
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value);
    }

    internal static int NextDeliveryId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId");
        [MethodImpl(MethodImplOptions.Synchronized)]
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value);
    }


    internal static DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigDateVal(s_data_config_xml, "Clock");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigDateVal(s_data_config_xml, "Clock", value);
    }

    internal static int bossId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigIntVal(s_data_config_xml, "bossId");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigIntVal(s_data_config_xml, "bossId", value);
    }

    internal static string bossPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigString(s_data_config_xml, "bossPassword");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigString(s_data_config_xml, "bossPassword", value);
    }

    internal static string? companyAdress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigNullableStringVal(s_data_config_xml, "companyAdress");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigNullableStringVal(s_data_config_xml, "companyAdress", value);
    }

    internal static double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "Latitude");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "Latitude", value);
    }

    internal static double? Longtitude // (שומר על האיות שלך)
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "Longtitude");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "Longtitude", value);
    }

    internal static double? MaxAirDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigNullableDoubleVal(s_data_config_xml, "MaxAirDistance");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigNullableDoubleVal(s_data_config_xml, "MaxAirDistance", value);
    }

    internal static double AvrageCarSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageCarSpeed");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageCarSpeed", value);
    }

    internal static double AvrageMCSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageMCSpeed");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageMCSpeed", value);
    }

    internal static double AvrageBCSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageBCSpeed");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageBCSpeed", value);
    }

    internal static double AvrageWalkSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvrageWalkSpeed");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvrageWalkSpeed", value);
    }

    internal static TimeSpan MaxTimeSupllyRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "MaxTimeSupllyRange");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "MaxTimeSupllyRange", value);
    }

    internal static TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "RiskRange");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "RiskRange", value);
    }

    internal static TimeSpan UnActiveTimeRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "UnActiveTimeRange");
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "UnActiveTimeRange", value);
    }


    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    internal static void Reset()
    {

        // מזהים רצים
        NextOrderId = startOrderId;       // כותב 1000 ל-XML
        NextDeliveryId = startDeliveryId; // כותב 10000 ל-XML

        // זמן לוגי
        Clock = DateTime.Now;

        // פרטי מנהל
        bossId = 123456789;
        bossPassword = "1234aA!!";

        // כתובת/מיקום חברה
        companyAdress = "המרכז האקדמי לב";
        Latitude = 31.77467922621765;
        Longtitude = 35.19386629387787;
        MaxAirDistance = 500;

        // מהירויות ממוצעות
        AvrageCarSpeed = 50;
        AvrageMCSpeed = 45;
        AvrageBCSpeed = 20;
        AvrageWalkSpeed = 10;

        // טווחי זמן - ברירת מחדל: שנה
        MaxTimeSupllyRange = TimeSpan.FromMinutes(60);
        RiskRange = TimeSpan.FromMinutes(45);
        UnActiveTimeRange = TimeSpan.FromDays(365);
    }
}