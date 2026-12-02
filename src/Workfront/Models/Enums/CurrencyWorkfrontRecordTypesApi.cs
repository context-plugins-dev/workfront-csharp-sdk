using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CurrencyWorkfrontRecordTypesApi>))]
public sealed record CurrencyWorkfrontRecordTypesApi : OpenStringEnum<CurrencyWorkfrontRecordTypesApi>
{
    private CurrencyWorkfrontRecordTypesApi(string value) : base(value)
    {
    }

    public static readonly CurrencyWorkfrontRecordTypesApi Aed = new("AED");

    public static readonly CurrencyWorkfrontRecordTypesApi Afn = new("AFN");

    public static readonly CurrencyWorkfrontRecordTypesApi All = new("ALL");

    public static readonly CurrencyWorkfrontRecordTypesApi Amd = new("AMD");

    public static readonly CurrencyWorkfrontRecordTypesApi Aon = new("AON");

    public static readonly CurrencyWorkfrontRecordTypesApi Ars = new("ARS");

    public static readonly CurrencyWorkfrontRecordTypesApi Aud = new("AUD");

    public static readonly CurrencyWorkfrontRecordTypesApi Azn = new("AZN");

    public static readonly CurrencyWorkfrontRecordTypesApi Bam = new("BAM");

    public static readonly CurrencyWorkfrontRecordTypesApi Bbd = new("BBD");

    public static readonly CurrencyWorkfrontRecordTypesApi Bdt = new("BDT");

    public static readonly CurrencyWorkfrontRecordTypesApi Bgl = new("BGL");

    public static readonly CurrencyWorkfrontRecordTypesApi Bhd = new("BHD");

    public static readonly CurrencyWorkfrontRecordTypesApi Bif = new("BIF");

    public static readonly CurrencyWorkfrontRecordTypesApi Bnd = new("BND");

    public static readonly CurrencyWorkfrontRecordTypesApi Bob = new("BOB");

    public static readonly CurrencyWorkfrontRecordTypesApi Brl = new("BRL");

    public static readonly CurrencyWorkfrontRecordTypesApi Bsd = new("BSD");

    public static readonly CurrencyWorkfrontRecordTypesApi Btn = new("BTN");

    public static readonly CurrencyWorkfrontRecordTypesApi Bwp = new("BWP");

    public static readonly CurrencyWorkfrontRecordTypesApi Byn = new("BYN");

    public static readonly CurrencyWorkfrontRecordTypesApi Bzd = new("BZD");

    public static readonly CurrencyWorkfrontRecordTypesApi Cad = new("CAD");

    public static readonly CurrencyWorkfrontRecordTypesApi Cdf = new("CDF");

    public static readonly CurrencyWorkfrontRecordTypesApi Chf = new("CHF");

    public static readonly CurrencyWorkfrontRecordTypesApi Clp = new("CLP");

    public static readonly CurrencyWorkfrontRecordTypesApi Cny = new("CNY");

    public static readonly CurrencyWorkfrontRecordTypesApi Cop = new("COP");

    public static readonly CurrencyWorkfrontRecordTypesApi Crc = new("CRC");

    public static readonly CurrencyWorkfrontRecordTypesApi Cup = new("CUP");

    public static readonly CurrencyWorkfrontRecordTypesApi Cve = new("CVE");

    public static readonly CurrencyWorkfrontRecordTypesApi Djf = new("DJF");

    public static readonly CurrencyWorkfrontRecordTypesApi Dkk = new("DKK");

    public static readonly CurrencyWorkfrontRecordTypesApi Dop = new("DOP");

    public static readonly CurrencyWorkfrontRecordTypesApi Dzd = new("DZD");

    public static readonly CurrencyWorkfrontRecordTypesApi Egp = new("EGP");

    public static readonly CurrencyWorkfrontRecordTypesApi Ern = new("ERN");

    public static readonly CurrencyWorkfrontRecordTypesApi Etb = new("ETB");

    public static readonly CurrencyWorkfrontRecordTypesApi Eur = new("EUR");

    public static readonly CurrencyWorkfrontRecordTypesApi Fjd = new("FJD");

    public static readonly CurrencyWorkfrontRecordTypesApi Gbp = new("GBP");

    public static readonly CurrencyWorkfrontRecordTypesApi Gel = new("GEL");

    public static readonly CurrencyWorkfrontRecordTypesApi Ghc = new("GHC");

    public static readonly CurrencyWorkfrontRecordTypesApi Gmd = new("GMD");

    public static readonly CurrencyWorkfrontRecordTypesApi Gnf = new("GNF");

    public static readonly CurrencyWorkfrontRecordTypesApi Gtq = new("GTQ");

    public static readonly CurrencyWorkfrontRecordTypesApi Gyd = new("GYD");

    public static readonly CurrencyWorkfrontRecordTypesApi Hnl = new("HNL");

    public static readonly CurrencyWorkfrontRecordTypesApi Hrk = new("HRK");

    public static readonly CurrencyWorkfrontRecordTypesApi Htg = new("HTG");

    public static readonly CurrencyWorkfrontRecordTypesApi Huf = new("HUF");

    public static readonly CurrencyWorkfrontRecordTypesApi Idr = new("IDR");

    public static readonly CurrencyWorkfrontRecordTypesApi Ils = new("ILS");

    public static readonly CurrencyWorkfrontRecordTypesApi Inr = new("INR");

    public static readonly CurrencyWorkfrontRecordTypesApi Iqd = new("IQD");

    public static readonly CurrencyWorkfrontRecordTypesApi Irr = new("IRR");

    public static readonly CurrencyWorkfrontRecordTypesApi Isk = new("ISK");

    public static readonly CurrencyWorkfrontRecordTypesApi Jmd = new("JMD");

    public static readonly CurrencyWorkfrontRecordTypesApi Jod = new("JOD");

    public static readonly CurrencyWorkfrontRecordTypesApi Jpy = new("JPY");

    public static readonly CurrencyWorkfrontRecordTypesApi Kes = new("KES");

    public static readonly CurrencyWorkfrontRecordTypesApi Kgs = new("KGS");

    public static readonly CurrencyWorkfrontRecordTypesApi Khr = new("KHR");

    public static readonly CurrencyWorkfrontRecordTypesApi Kmf = new("KMF");

    public static readonly CurrencyWorkfrontRecordTypesApi Kpw = new("KPW");

    public static readonly CurrencyWorkfrontRecordTypesApi Krw = new("KRW");

    public static readonly CurrencyWorkfrontRecordTypesApi Kwd = new("KWD");

    public static readonly CurrencyWorkfrontRecordTypesApi Kzt = new("KZT");

    public static readonly CurrencyWorkfrontRecordTypesApi Lak = new("LAK");

    public static readonly CurrencyWorkfrontRecordTypesApi Lbp = new("LBP");

    public static readonly CurrencyWorkfrontRecordTypesApi Lkr = new("LKR");

    public static readonly CurrencyWorkfrontRecordTypesApi Lrd = new("LRD");

    public static readonly CurrencyWorkfrontRecordTypesApi Lsl = new("LSL");

    public static readonly CurrencyWorkfrontRecordTypesApi Lyd = new("LYD");

    public static readonly CurrencyWorkfrontRecordTypesApi Mad = new("MAD");

    public static readonly CurrencyWorkfrontRecordTypesApi Mdl = new("MDL");

    public static readonly CurrencyWorkfrontRecordTypesApi Mga = new("MGA");

    public static readonly CurrencyWorkfrontRecordTypesApi Mkd = new("MKD");

    public static readonly CurrencyWorkfrontRecordTypesApi Mmk = new("MMK");

    public static readonly CurrencyWorkfrontRecordTypesApi Mnt = new("MNT");

    public static readonly CurrencyWorkfrontRecordTypesApi Mru = new("MRU");

    public static readonly CurrencyWorkfrontRecordTypesApi Mur = new("MUR");

    public static readonly CurrencyWorkfrontRecordTypesApi Mvr = new("MVR");

    public static readonly CurrencyWorkfrontRecordTypesApi Mwk = new("MWK");

    public static readonly CurrencyWorkfrontRecordTypesApi Mxn = new("MXN");

    public static readonly CurrencyWorkfrontRecordTypesApi Myr = new("MYR");

    public static readonly CurrencyWorkfrontRecordTypesApi Mzm = new("MZM");

    public static readonly CurrencyWorkfrontRecordTypesApi Nad = new("NAD");

    public static readonly CurrencyWorkfrontRecordTypesApi Ngn = new("NGN");

    public static readonly CurrencyWorkfrontRecordTypesApi Nio = new("NIO");

    public static readonly CurrencyWorkfrontRecordTypesApi Nok = new("NOK");

    public static readonly CurrencyWorkfrontRecordTypesApi Npr = new("NPR");

    public static readonly CurrencyWorkfrontRecordTypesApi Nzd = new("NZD");

    public static readonly CurrencyWorkfrontRecordTypesApi Omr = new("OMR");

    public static readonly CurrencyWorkfrontRecordTypesApi Pab = new("PAB");

    public static readonly CurrencyWorkfrontRecordTypesApi Pen = new("PEN");

    public static readonly CurrencyWorkfrontRecordTypesApi Pgk = new("PGK");

    public static readonly CurrencyWorkfrontRecordTypesApi Php = new("PHP");

    public static readonly CurrencyWorkfrontRecordTypesApi Pkr = new("PKR");

    public static readonly CurrencyWorkfrontRecordTypesApi Pln = new("PLN");

    public static readonly CurrencyWorkfrontRecordTypesApi Pyg = new("PYG");

    public static readonly CurrencyWorkfrontRecordTypesApi Qar = new("QAR");

    public static readonly CurrencyWorkfrontRecordTypesApi Ron = new("RON");

    public static readonly CurrencyWorkfrontRecordTypesApi Rsd = new("RSD");

    public static readonly CurrencyWorkfrontRecordTypesApi Rub = new("RUB");

    public static readonly CurrencyWorkfrontRecordTypesApi Rwf = new("RWF");

    public static readonly CurrencyWorkfrontRecordTypesApi Sar = new("SAR");

    public static readonly CurrencyWorkfrontRecordTypesApi Sbd = new("SBD");

    public static readonly CurrencyWorkfrontRecordTypesApi Scr = new("SCR");

    public static readonly CurrencyWorkfrontRecordTypesApi Sdg = new("SDG");

    public static readonly CurrencyWorkfrontRecordTypesApi Sek = new("SEK");

    public static readonly CurrencyWorkfrontRecordTypesApi Sgd = new("SGD");

    public static readonly CurrencyWorkfrontRecordTypesApi Sll = new("SLL");

    public static readonly CurrencyWorkfrontRecordTypesApi Sos = new("SOS");

    public static readonly CurrencyWorkfrontRecordTypesApi Srd = new("SRD");

    public static readonly CurrencyWorkfrontRecordTypesApi Ssp = new("SSP");

    public static readonly CurrencyWorkfrontRecordTypesApi Stn = new("STN");

    public static readonly CurrencyWorkfrontRecordTypesApi Syp = new("SYP");

    public static readonly CurrencyWorkfrontRecordTypesApi Szl = new("SZL");

    public static readonly CurrencyWorkfrontRecordTypesApi Thb = new("THB");

    public static readonly CurrencyWorkfrontRecordTypesApi Tjs = new("TJS");

    public static readonly CurrencyWorkfrontRecordTypesApi Tmt = new("TMT");

    public static readonly CurrencyWorkfrontRecordTypesApi Tnd = new("TND");

    public static readonly CurrencyWorkfrontRecordTypesApi Top = new("TOP");

    public static readonly CurrencyWorkfrontRecordTypesApi Try = new("TRY");

    public static readonly CurrencyWorkfrontRecordTypesApi Ttd = new("TTD");

    public static readonly CurrencyWorkfrontRecordTypesApi Tzs = new("TZS");

    public static readonly CurrencyWorkfrontRecordTypesApi Uah = new("UAH");

    public static readonly CurrencyWorkfrontRecordTypesApi Ugs = new("UGS");

    public static readonly CurrencyWorkfrontRecordTypesApi Usd = new("USD");

    public static readonly CurrencyWorkfrontRecordTypesApi Uyu = new("UYU");

    public static readonly CurrencyWorkfrontRecordTypesApi Uzs = new("UZS");

    public static readonly CurrencyWorkfrontRecordTypesApi Vef = new("VEF");

    public static readonly CurrencyWorkfrontRecordTypesApi Vnd = new("VND");

    public static readonly CurrencyWorkfrontRecordTypesApi Vuv = new("VUV");

    public static readonly CurrencyWorkfrontRecordTypesApi Wst = new("WST");

    public static readonly CurrencyWorkfrontRecordTypesApi Xaf = new("XAF");

    public static readonly CurrencyWorkfrontRecordTypesApi Xcd = new("XCD");

    public static readonly CurrencyWorkfrontRecordTypesApi Xof = new("XOF");

    public static readonly CurrencyWorkfrontRecordTypesApi Yer = new("YER");

    public static readonly CurrencyWorkfrontRecordTypesApi Zar = new("ZAR");

    public static readonly CurrencyWorkfrontRecordTypesApi Zmk = new("ZMK");

    public static readonly CurrencyWorkfrontRecordTypesApi Zwd = new("ZWD");

    public TResult Match<TResult>(Func<TResult> onAed,
        Func<TResult> onAfn,
        Func<TResult> onAll,
        Func<TResult> onAmd,
        Func<TResult> onAon,
        Func<TResult> onArs,
        Func<TResult> onAud,
        Func<TResult> onAzn,
        Func<TResult> onBam,
        Func<TResult> onBbd,
        Func<TResult> onBdt,
        Func<TResult> onBgl,
        Func<TResult> onBhd,
        Func<TResult> onBif,
        Func<TResult> onBnd,
        Func<TResult> onBob,
        Func<TResult> onBrl,
        Func<TResult> onBsd,
        Func<TResult> onBtn,
        Func<TResult> onBwp,
        Func<TResult> onByn,
        Func<TResult> onBzd,
        Func<TResult> onCad,
        Func<TResult> onCdf,
        Func<TResult> onChf,
        Func<TResult> onClp,
        Func<TResult> onCny,
        Func<TResult> onCop,
        Func<TResult> onCrc,
        Func<TResult> onCup,
        Func<TResult> onCve,
        Func<TResult> onDjf,
        Func<TResult> onDkk,
        Func<TResult> onDop,
        Func<TResult> onDzd,
        Func<TResult> onEgp,
        Func<TResult> onErn,
        Func<TResult> onEtb,
        Func<TResult> onEur,
        Func<TResult> onFjd,
        Func<TResult> onGbp,
        Func<TResult> onGel,
        Func<TResult> onGhc,
        Func<TResult> onGmd,
        Func<TResult> onGnf,
        Func<TResult> onGtq,
        Func<TResult> onGyd,
        Func<TResult> onHnl,
        Func<TResult> onHrk,
        Func<TResult> onHtg,
        Func<TResult> onHuf,
        Func<TResult> onIdr,
        Func<TResult> onIls,
        Func<TResult> onInr,
        Func<TResult> onIqd,
        Func<TResult> onIrr,
        Func<TResult> onIsk,
        Func<TResult> onJmd,
        Func<TResult> onJod,
        Func<TResult> onJpy,
        Func<TResult> onKes,
        Func<TResult> onKgs,
        Func<TResult> onKhr,
        Func<TResult> onKmf,
        Func<TResult> onKpw,
        Func<TResult> onKrw,
        Func<TResult> onKwd,
        Func<TResult> onKzt,
        Func<TResult> onLak,
        Func<TResult> onLbp,
        Func<TResult> onLkr,
        Func<TResult> onLrd,
        Func<TResult> onLsl,
        Func<TResult> onLyd,
        Func<TResult> onMad,
        Func<TResult> onMdl,
        Func<TResult> onMga,
        Func<TResult> onMkd,
        Func<TResult> onMmk,
        Func<TResult> onMnt,
        Func<TResult> onMru,
        Func<TResult> onMur,
        Func<TResult> onMvr,
        Func<TResult> onMwk,
        Func<TResult> onMxn,
        Func<TResult> onMyr,
        Func<TResult> onMzm,
        Func<TResult> onNad,
        Func<TResult> onNgn,
        Func<TResult> onNio,
        Func<TResult> onNok,
        Func<TResult> onNpr,
        Func<TResult> onNzd,
        Func<TResult> onOmr,
        Func<TResult> onPab,
        Func<TResult> onPen,
        Func<TResult> onPgk,
        Func<TResult> onPhp,
        Func<TResult> onPkr,
        Func<TResult> onPln,
        Func<TResult> onPyg,
        Func<TResult> onQar,
        Func<TResult> onRon,
        Func<TResult> onRsd,
        Func<TResult> onRub,
        Func<TResult> onRwf,
        Func<TResult> onSar,
        Func<TResult> onSbd,
        Func<TResult> onScr,
        Func<TResult> onSdg,
        Func<TResult> onSek,
        Func<TResult> onSgd,
        Func<TResult> onSll,
        Func<TResult> onSos,
        Func<TResult> onSrd,
        Func<TResult> onSsp,
        Func<TResult> onStn,
        Func<TResult> onSyp,
        Func<TResult> onSzl,
        Func<TResult> onThb,
        Func<TResult> onTjs,
        Func<TResult> onTmt,
        Func<TResult> onTnd,
        Func<TResult> onTop,
        Func<TResult> onTry,
        Func<TResult> onTtd,
        Func<TResult> onTzs,
        Func<TResult> onUah,
        Func<TResult> onUgs,
        Func<TResult> onUsd,
        Func<TResult> onUyu,
        Func<TResult> onUzs,
        Func<TResult> onVef,
        Func<TResult> onVnd,
        Func<TResult> onVuv,
        Func<TResult> onWst,
        Func<TResult> onXaf,
        Func<TResult> onXcd,
        Func<TResult> onXof,
        Func<TResult> onYer,
        Func<TResult> onZar,
        Func<TResult> onZmk,
        Func<TResult> onZwd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aed => onAed(),
            _ when this == Afn => onAfn(),
            _ when this == All => onAll(),
            _ when this == Amd => onAmd(),
            _ when this == Aon => onAon(),
            _ when this == Ars => onArs(),
            _ when this == Aud => onAud(),
            _ when this == Azn => onAzn(),
            _ when this == Bam => onBam(),
            _ when this == Bbd => onBbd(),
            _ when this == Bdt => onBdt(),
            _ when this == Bgl => onBgl(),
            _ when this == Bhd => onBhd(),
            _ when this == Bif => onBif(),
            _ when this == Bnd => onBnd(),
            _ when this == Bob => onBob(),
            _ when this == Brl => onBrl(),
            _ when this == Bsd => onBsd(),
            _ when this == Btn => onBtn(),
            _ when this == Bwp => onBwp(),
            _ when this == Byn => onByn(),
            _ when this == Bzd => onBzd(),
            _ when this == Cad => onCad(),
            _ when this == Cdf => onCdf(),
            _ when this == Chf => onChf(),
            _ when this == Clp => onClp(),
            _ when this == Cny => onCny(),
            _ when this == Cop => onCop(),
            _ when this == Crc => onCrc(),
            _ when this == Cup => onCup(),
            _ when this == Cve => onCve(),
            _ when this == Djf => onDjf(),
            _ when this == Dkk => onDkk(),
            _ when this == Dop => onDop(),
            _ when this == Dzd => onDzd(),
            _ when this == Egp => onEgp(),
            _ when this == Ern => onErn(),
            _ when this == Etb => onEtb(),
            _ when this == Eur => onEur(),
            _ when this == Fjd => onFjd(),
            _ when this == Gbp => onGbp(),
            _ when this == Gel => onGel(),
            _ when this == Ghc => onGhc(),
            _ when this == Gmd => onGmd(),
            _ when this == Gnf => onGnf(),
            _ when this == Gtq => onGtq(),
            _ when this == Gyd => onGyd(),
            _ when this == Hnl => onHnl(),
            _ when this == Hrk => onHrk(),
            _ when this == Htg => onHtg(),
            _ when this == Huf => onHuf(),
            _ when this == Idr => onIdr(),
            _ when this == Ils => onIls(),
            _ when this == Inr => onInr(),
            _ when this == Iqd => onIqd(),
            _ when this == Irr => onIrr(),
            _ when this == Isk => onIsk(),
            _ when this == Jmd => onJmd(),
            _ when this == Jod => onJod(),
            _ when this == Jpy => onJpy(),
            _ when this == Kes => onKes(),
            _ when this == Kgs => onKgs(),
            _ when this == Khr => onKhr(),
            _ when this == Kmf => onKmf(),
            _ when this == Kpw => onKpw(),
            _ when this == Krw => onKrw(),
            _ when this == Kwd => onKwd(),
            _ when this == Kzt => onKzt(),
            _ when this == Lak => onLak(),
            _ when this == Lbp => onLbp(),
            _ when this == Lkr => onLkr(),
            _ when this == Lrd => onLrd(),
            _ when this == Lsl => onLsl(),
            _ when this == Lyd => onLyd(),
            _ when this == Mad => onMad(),
            _ when this == Mdl => onMdl(),
            _ when this == Mga => onMga(),
            _ when this == Mkd => onMkd(),
            _ when this == Mmk => onMmk(),
            _ when this == Mnt => onMnt(),
            _ when this == Mru => onMru(),
            _ when this == Mur => onMur(),
            _ when this == Mvr => onMvr(),
            _ when this == Mwk => onMwk(),
            _ when this == Mxn => onMxn(),
            _ when this == Myr => onMyr(),
            _ when this == Mzm => onMzm(),
            _ when this == Nad => onNad(),
            _ when this == Ngn => onNgn(),
            _ when this == Nio => onNio(),
            _ when this == Nok => onNok(),
            _ when this == Npr => onNpr(),
            _ when this == Nzd => onNzd(),
            _ when this == Omr => onOmr(),
            _ when this == Pab => onPab(),
            _ when this == Pen => onPen(),
            _ when this == Pgk => onPgk(),
            _ when this == Php => onPhp(),
            _ when this == Pkr => onPkr(),
            _ when this == Pln => onPln(),
            _ when this == Pyg => onPyg(),
            _ when this == Qar => onQar(),
            _ when this == Ron => onRon(),
            _ when this == Rsd => onRsd(),
            _ when this == Rub => onRub(),
            _ when this == Rwf => onRwf(),
            _ when this == Sar => onSar(),
            _ when this == Sbd => onSbd(),
            _ when this == Scr => onScr(),
            _ when this == Sdg => onSdg(),
            _ when this == Sek => onSek(),
            _ when this == Sgd => onSgd(),
            _ when this == Sll => onSll(),
            _ when this == Sos => onSos(),
            _ when this == Srd => onSrd(),
            _ when this == Ssp => onSsp(),
            _ when this == Stn => onStn(),
            _ when this == Syp => onSyp(),
            _ when this == Szl => onSzl(),
            _ when this == Thb => onThb(),
            _ when this == Tjs => onTjs(),
            _ when this == Tmt => onTmt(),
            _ when this == Tnd => onTnd(),
            _ when this == Top => onTop(),
            _ when this == Try => onTry(),
            _ when this == Ttd => onTtd(),
            _ when this == Tzs => onTzs(),
            _ when this == Uah => onUah(),
            _ when this == Ugs => onUgs(),
            _ when this == Usd => onUsd(),
            _ when this == Uyu => onUyu(),
            _ when this == Uzs => onUzs(),
            _ when this == Vef => onVef(),
            _ when this == Vnd => onVnd(),
            _ when this == Vuv => onVuv(),
            _ when this == Wst => onWst(),
            _ when this == Xaf => onXaf(),
            _ when this == Xcd => onXcd(),
            _ when this == Xof => onXof(),
            _ when this == Yer => onYer(),
            _ when this == Zar => onZar(),
            _ when this == Zmk => onZmk(),
            _ when this == Zwd => onZwd(),
            _ => otherwise(Value)
        };

    public void Match(Action onAed,
        Action onAfn,
        Action onAll,
        Action onAmd,
        Action onAon,
        Action onArs,
        Action onAud,
        Action onAzn,
        Action onBam,
        Action onBbd,
        Action onBdt,
        Action onBgl,
        Action onBhd,
        Action onBif,
        Action onBnd,
        Action onBob,
        Action onBrl,
        Action onBsd,
        Action onBtn,
        Action onBwp,
        Action onByn,
        Action onBzd,
        Action onCad,
        Action onCdf,
        Action onChf,
        Action onClp,
        Action onCny,
        Action onCop,
        Action onCrc,
        Action onCup,
        Action onCve,
        Action onDjf,
        Action onDkk,
        Action onDop,
        Action onDzd,
        Action onEgp,
        Action onErn,
        Action onEtb,
        Action onEur,
        Action onFjd,
        Action onGbp,
        Action onGel,
        Action onGhc,
        Action onGmd,
        Action onGnf,
        Action onGtq,
        Action onGyd,
        Action onHnl,
        Action onHrk,
        Action onHtg,
        Action onHuf,
        Action onIdr,
        Action onIls,
        Action onInr,
        Action onIqd,
        Action onIrr,
        Action onIsk,
        Action onJmd,
        Action onJod,
        Action onJpy,
        Action onKes,
        Action onKgs,
        Action onKhr,
        Action onKmf,
        Action onKpw,
        Action onKrw,
        Action onKwd,
        Action onKzt,
        Action onLak,
        Action onLbp,
        Action onLkr,
        Action onLrd,
        Action onLsl,
        Action onLyd,
        Action onMad,
        Action onMdl,
        Action onMga,
        Action onMkd,
        Action onMmk,
        Action onMnt,
        Action onMru,
        Action onMur,
        Action onMvr,
        Action onMwk,
        Action onMxn,
        Action onMyr,
        Action onMzm,
        Action onNad,
        Action onNgn,
        Action onNio,
        Action onNok,
        Action onNpr,
        Action onNzd,
        Action onOmr,
        Action onPab,
        Action onPen,
        Action onPgk,
        Action onPhp,
        Action onPkr,
        Action onPln,
        Action onPyg,
        Action onQar,
        Action onRon,
        Action onRsd,
        Action onRub,
        Action onRwf,
        Action onSar,
        Action onSbd,
        Action onScr,
        Action onSdg,
        Action onSek,
        Action onSgd,
        Action onSll,
        Action onSos,
        Action onSrd,
        Action onSsp,
        Action onStn,
        Action onSyp,
        Action onSzl,
        Action onThb,
        Action onTjs,
        Action onTmt,
        Action onTnd,
        Action onTop,
        Action onTry,
        Action onTtd,
        Action onTzs,
        Action onUah,
        Action onUgs,
        Action onUsd,
        Action onUyu,
        Action onUzs,
        Action onVef,
        Action onVnd,
        Action onVuv,
        Action onWst,
        Action onXaf,
        Action onXcd,
        Action onXof,
        Action onYer,
        Action onZar,
        Action onZmk,
        Action onZwd,
        Action<string> otherwise)
    {
        if (this == Aed) onAed();
        else if (this == Afn) onAfn();
        else if (this == All) onAll();
        else if (this == Amd) onAmd();
        else if (this == Aon) onAon();
        else if (this == Ars) onArs();
        else if (this == Aud) onAud();
        else if (this == Azn) onAzn();
        else if (this == Bam) onBam();
        else if (this == Bbd) onBbd();
        else if (this == Bdt) onBdt();
        else if (this == Bgl) onBgl();
        else if (this == Bhd) onBhd();
        else if (this == Bif) onBif();
        else if (this == Bnd) onBnd();
        else if (this == Bob) onBob();
        else if (this == Brl) onBrl();
        else if (this == Bsd) onBsd();
        else if (this == Btn) onBtn();
        else if (this == Bwp) onBwp();
        else if (this == Byn) onByn();
        else if (this == Bzd) onBzd();
        else if (this == Cad) onCad();
        else if (this == Cdf) onCdf();
        else if (this == Chf) onChf();
        else if (this == Clp) onClp();
        else if (this == Cny) onCny();
        else if (this == Cop) onCop();
        else if (this == Crc) onCrc();
        else if (this == Cup) onCup();
        else if (this == Cve) onCve();
        else if (this == Djf) onDjf();
        else if (this == Dkk) onDkk();
        else if (this == Dop) onDop();
        else if (this == Dzd) onDzd();
        else if (this == Egp) onEgp();
        else if (this == Ern) onErn();
        else if (this == Etb) onEtb();
        else if (this == Eur) onEur();
        else if (this == Fjd) onFjd();
        else if (this == Gbp) onGbp();
        else if (this == Gel) onGel();
        else if (this == Ghc) onGhc();
        else if (this == Gmd) onGmd();
        else if (this == Gnf) onGnf();
        else if (this == Gtq) onGtq();
        else if (this == Gyd) onGyd();
        else if (this == Hnl) onHnl();
        else if (this == Hrk) onHrk();
        else if (this == Htg) onHtg();
        else if (this == Huf) onHuf();
        else if (this == Idr) onIdr();
        else if (this == Ils) onIls();
        else if (this == Inr) onInr();
        else if (this == Iqd) onIqd();
        else if (this == Irr) onIrr();
        else if (this == Isk) onIsk();
        else if (this == Jmd) onJmd();
        else if (this == Jod) onJod();
        else if (this == Jpy) onJpy();
        else if (this == Kes) onKes();
        else if (this == Kgs) onKgs();
        else if (this == Khr) onKhr();
        else if (this == Kmf) onKmf();
        else if (this == Kpw) onKpw();
        else if (this == Krw) onKrw();
        else if (this == Kwd) onKwd();
        else if (this == Kzt) onKzt();
        else if (this == Lak) onLak();
        else if (this == Lbp) onLbp();
        else if (this == Lkr) onLkr();
        else if (this == Lrd) onLrd();
        else if (this == Lsl) onLsl();
        else if (this == Lyd) onLyd();
        else if (this == Mad) onMad();
        else if (this == Mdl) onMdl();
        else if (this == Mga) onMga();
        else if (this == Mkd) onMkd();
        else if (this == Mmk) onMmk();
        else if (this == Mnt) onMnt();
        else if (this == Mru) onMru();
        else if (this == Mur) onMur();
        else if (this == Mvr) onMvr();
        else if (this == Mwk) onMwk();
        else if (this == Mxn) onMxn();
        else if (this == Myr) onMyr();
        else if (this == Mzm) onMzm();
        else if (this == Nad) onNad();
        else if (this == Ngn) onNgn();
        else if (this == Nio) onNio();
        else if (this == Nok) onNok();
        else if (this == Npr) onNpr();
        else if (this == Nzd) onNzd();
        else if (this == Omr) onOmr();
        else if (this == Pab) onPab();
        else if (this == Pen) onPen();
        else if (this == Pgk) onPgk();
        else if (this == Php) onPhp();
        else if (this == Pkr) onPkr();
        else if (this == Pln) onPln();
        else if (this == Pyg) onPyg();
        else if (this == Qar) onQar();
        else if (this == Ron) onRon();
        else if (this == Rsd) onRsd();
        else if (this == Rub) onRub();
        else if (this == Rwf) onRwf();
        else if (this == Sar) onSar();
        else if (this == Sbd) onSbd();
        else if (this == Scr) onScr();
        else if (this == Sdg) onSdg();
        else if (this == Sek) onSek();
        else if (this == Sgd) onSgd();
        else if (this == Sll) onSll();
        else if (this == Sos) onSos();
        else if (this == Srd) onSrd();
        else if (this == Ssp) onSsp();
        else if (this == Stn) onStn();
        else if (this == Syp) onSyp();
        else if (this == Szl) onSzl();
        else if (this == Thb) onThb();
        else if (this == Tjs) onTjs();
        else if (this == Tmt) onTmt();
        else if (this == Tnd) onTnd();
        else if (this == Top) onTop();
        else if (this == Try) onTry();
        else if (this == Ttd) onTtd();
        else if (this == Tzs) onTzs();
        else if (this == Uah) onUah();
        else if (this == Ugs) onUgs();
        else if (this == Usd) onUsd();
        else if (this == Uyu) onUyu();
        else if (this == Uzs) onUzs();
        else if (this == Vef) onVef();
        else if (this == Vnd) onVnd();
        else if (this == Vuv) onVuv();
        else if (this == Wst) onWst();
        else if (this == Xaf) onXaf();
        else if (this == Xcd) onXcd();
        else if (this == Xof) onXof();
        else if (this == Yer) onYer();
        else if (this == Zar) onZar();
        else if (this == Zmk) onZmk();
        else if (this == Zwd) onZwd();
        else otherwise(Value);
    }
}
