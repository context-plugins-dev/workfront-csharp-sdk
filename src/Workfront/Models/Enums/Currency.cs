using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Currency code (e.g. USD, EUR, GBP); only for currency fields
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Currency>))]
public sealed record Currency : OpenStringEnum<Currency>
{
    private Currency(string value) : base(value)
    {
    }

    public static readonly Currency Aed = new("AED");

    public static readonly Currency Afn = new("AFN");

    public static readonly Currency All = new("ALL");

    public static readonly Currency Amd = new("AMD");

    public static readonly Currency Aon = new("AON");

    public static readonly Currency Ars = new("ARS");

    public static readonly Currency Aud = new("AUD");

    public static readonly Currency Azn = new("AZN");

    public static readonly Currency Bam = new("BAM");

    public static readonly Currency Bbd = new("BBD");

    public static readonly Currency Bdt = new("BDT");

    public static readonly Currency Bgl = new("BGL");

    public static readonly Currency Bhd = new("BHD");

    public static readonly Currency Bif = new("BIF");

    public static readonly Currency Bnd = new("BND");

    public static readonly Currency Bob = new("BOB");

    public static readonly Currency Brl = new("BRL");

    public static readonly Currency Bsd = new("BSD");

    public static readonly Currency Btn = new("BTN");

    public static readonly Currency Bwp = new("BWP");

    public static readonly Currency Byn = new("BYN");

    public static readonly Currency Bzd = new("BZD");

    public static readonly Currency Cad = new("CAD");

    public static readonly Currency Cdf = new("CDF");

    public static readonly Currency Chf = new("CHF");

    public static readonly Currency Clp = new("CLP");

    public static readonly Currency Cny = new("CNY");

    public static readonly Currency Cop = new("COP");

    public static readonly Currency Crc = new("CRC");

    public static readonly Currency Cup = new("CUP");

    public static readonly Currency Cve = new("CVE");

    public static readonly Currency Djf = new("DJF");

    public static readonly Currency Dkk = new("DKK");

    public static readonly Currency Dop = new("DOP");

    public static readonly Currency Dzd = new("DZD");

    public static readonly Currency Egp = new("EGP");

    public static readonly Currency Ern = new("ERN");

    public static readonly Currency Etb = new("ETB");

    public static readonly Currency Eur = new("EUR");

    public static readonly Currency Fjd = new("FJD");

    public static readonly Currency Gbp = new("GBP");

    public static readonly Currency Gel = new("GEL");

    public static readonly Currency Ghc = new("GHC");

    public static readonly Currency Gmd = new("GMD");

    public static readonly Currency Gnf = new("GNF");

    public static readonly Currency Gtq = new("GTQ");

    public static readonly Currency Gyd = new("GYD");

    public static readonly Currency Hnl = new("HNL");

    public static readonly Currency Hrk = new("HRK");

    public static readonly Currency Htg = new("HTG");

    public static readonly Currency Huf = new("HUF");

    public static readonly Currency Idr = new("IDR");

    public static readonly Currency Ils = new("ILS");

    public static readonly Currency Inr = new("INR");

    public static readonly Currency Iqd = new("IQD");

    public static readonly Currency Irr = new("IRR");

    public static readonly Currency Isk = new("ISK");

    public static readonly Currency Jmd = new("JMD");

    public static readonly Currency Jod = new("JOD");

    public static readonly Currency Jpy = new("JPY");

    public static readonly Currency Kes = new("KES");

    public static readonly Currency Kgs = new("KGS");

    public static readonly Currency Khr = new("KHR");

    public static readonly Currency Kmf = new("KMF");

    public static readonly Currency Kpw = new("KPW");

    public static readonly Currency Krw = new("KRW");

    public static readonly Currency Kwd = new("KWD");

    public static readonly Currency Kzt = new("KZT");

    public static readonly Currency Lak = new("LAK");

    public static readonly Currency Lbp = new("LBP");

    public static readonly Currency Lkr = new("LKR");

    public static readonly Currency Lrd = new("LRD");

    public static readonly Currency Lsl = new("LSL");

    public static readonly Currency Lyd = new("LYD");

    public static readonly Currency Mad = new("MAD");

    public static readonly Currency Mdl = new("MDL");

    public static readonly Currency Mga = new("MGA");

    public static readonly Currency Mkd = new("MKD");

    public static readonly Currency Mmk = new("MMK");

    public static readonly Currency Mnt = new("MNT");

    public static readonly Currency Mru = new("MRU");

    public static readonly Currency Mur = new("MUR");

    public static readonly Currency Mvr = new("MVR");

    public static readonly Currency Mwk = new("MWK");

    public static readonly Currency Mxn = new("MXN");

    public static readonly Currency Myr = new("MYR");

    public static readonly Currency Mzm = new("MZM");

    public static readonly Currency Nad = new("NAD");

    public static readonly Currency Ngn = new("NGN");

    public static readonly Currency Nio = new("NIO");

    public static readonly Currency Nok = new("NOK");

    public static readonly Currency Npr = new("NPR");

    public static readonly Currency Nzd = new("NZD");

    public static readonly Currency Omr = new("OMR");

    public static readonly Currency Pab = new("PAB");

    public static readonly Currency Pen = new("PEN");

    public static readonly Currency Pgk = new("PGK");

    public static readonly Currency Php = new("PHP");

    public static readonly Currency Pkr = new("PKR");

    public static readonly Currency Pln = new("PLN");

    public static readonly Currency Pyg = new("PYG");

    public static readonly Currency Qar = new("QAR");

    public static readonly Currency Ron = new("RON");

    public static readonly Currency Rsd = new("RSD");

    public static readonly Currency Rub = new("RUB");

    public static readonly Currency Rwf = new("RWF");

    public static readonly Currency Sar = new("SAR");

    public static readonly Currency Sbd = new("SBD");

    public static readonly Currency Scr = new("SCR");

    public static readonly Currency Sdg = new("SDG");

    public static readonly Currency Sek = new("SEK");

    public static readonly Currency Sgd = new("SGD");

    public static readonly Currency Sll = new("SLL");

    public static readonly Currency Sos = new("SOS");

    public static readonly Currency Srd = new("SRD");

    public static readonly Currency Ssp = new("SSP");

    public static readonly Currency Stn = new("STN");

    public static readonly Currency Syp = new("SYP");

    public static readonly Currency Szl = new("SZL");

    public static readonly Currency Thb = new("THB");

    public static readonly Currency Tjs = new("TJS");

    public static readonly Currency Tmt = new("TMT");

    public static readonly Currency Tnd = new("TND");

    public static readonly Currency Top = new("TOP");

    public static readonly Currency Try = new("TRY");

    public static readonly Currency Ttd = new("TTD");

    public static readonly Currency Tzs = new("TZS");

    public static readonly Currency Uah = new("UAH");

    public static readonly Currency Ugs = new("UGS");

    public static readonly Currency Usd = new("USD");

    public static readonly Currency Uyu = new("UYU");

    public static readonly Currency Uzs = new("UZS");

    public static readonly Currency Vef = new("VEF");

    public static readonly Currency Vnd = new("VND");

    public static readonly Currency Vuv = new("VUV");

    public static readonly Currency Wst = new("WST");

    public static readonly Currency Xaf = new("XAF");

    public static readonly Currency Xcd = new("XCD");

    public static readonly Currency Xof = new("XOF");

    public static readonly Currency Yer = new("YER");

    public static readonly Currency Zar = new("ZAR");

    public static readonly Currency Zmk = new("ZMK");

    public static readonly Currency Zwd = new("ZWD");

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
