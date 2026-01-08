//getPersianDate = (format, currentdate) => {
function ToShamsi(format, currentdate) {
    let week = new Array("يكشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنج شنبه", "جمعه", "شنبه")
    let months = new Array("فروردين", "ارديبهشت", "خرداد", "تير", "مرداد", "شهريور", "مهر", "آبان", "آذر", "دي", "بهمن", "اسفند");
    let today = currentdate;//new Date();
    let d = today.getDay();
    let day = today.getDate();
    let month = today.getMonth() + 1;
    let year = today.getYear();
    year = (window.navigator.userAgent.indexOf('MSIE') > 0) ? year : 1900 + year;
    if (year == 0) {
        year = 2000;
    }
    if (year < 100) {
        year += 1900;
    }
    y = 1;
    for (i = 0; i < 3000; i += 4) {
        if (year == i) {
            y = 2;
        }
    }
    for (i = 1; i < 3000; i += 4) {
        if (year == i) {
            y = 3;
        }
    }
    if (y == 1) {
        year -= ((month < 3) || ((month == 3) && (day < 21))) ? 622 : 621;
        switch (month) {
            case 1:
                (day < 21) ? (month = 10, day += 10) : (month = 11, day -= 20);
                break;
            case 2:
                (day < 20) ? (month = 11, day += 11) : (month = 12, day -= 19);
                break;
            case 3:
                (day < 21) ? (month = 12, day += 9) : (month = 1, day -= 20);
                break;
            case 4:
                (day < 21) ? (month = 1, day += 11) : (month = 2, day -= 20);
                break;
            case 5:
            case 6:
                (day < 22) ? (month -= 3, day += 10) : (month -= 2, day -= 21);
                break;
            case 7:
            case 8:
            case 9:
                (day < 23) ? (month -= 3, day += 9) : (month -= 2, day -= 22);
                break;
            case 10:
                (day < 23) ? (month = 7, day += 8) : (month = 8, day -= 22);
                break;
            case 11:
            case 12:
                (day < 22) ? (month -= 3, day += 9) : (month -= 2, day -= 21);
                break;
            default:
                break;
        }
    }
    if (y == 2) {
        year -= ((month < 3) || ((month == 3) && (day < 20))) ? 622 : 621;
        switch (month) {
            case 1:
                (day < 21) ? (month = 10, day += 10) : (month = 11, day -= 20);
                break;
            case 2:
                (day < 20) ? (month = 11, day += 11) : (month = 12, day -= 19);
                break;
            case 3:
                (day < 20) ? (month = 12, day += 10) : (month = 1, day -= 19);
                break;
            case 4:
                (day < 20) ? (month = 1, day += 12) : (month = 2, day -= 19);
                break;
            case 5:
                (day < 21) ? (month = 2, day += 11) : (month = 3, day -= 20);
                break;
            case 6:
                (day < 21) ? (month = 3, day += 11) : (month = 4, day -= 20);
                break;
            case 7:
                (day < 22) ? (month = 4, day += 10) : (month = 5, day -= 21);
                break;
            case 8:
                (day < 22) ? (month = 5, day += 10) : (month = 6, day -= 21);
                break;
            case 9:
                (day < 22) ? (month = 6, day += 10) : (month = 7, day -= 21);
                break;
            case 10:
                (day < 22) ? (month = 7, day += 9) : (month = 8, day -= 21);
                break;
            case 11:
                (day < 21) ? (month = 8, day += 10) : (month = 9, day -= 20);
                break;
            case 12:
                (day < 21) ? (month = 9, day += 10) : (month = 10, day -= 20);
                break;
            default:
                break;
        }
    }
    if (y == 3) {
        year -= ((month < 3) || ((month == 3) && (day < 21))) ? 622 : 621;
        switch (month) {
            case 1:
                (day < 20) ? (month = 10, day += 11) : (month = 11, day -= 19);
                break;
            case 2:
                (day < 19) ? (month = 11, day += 12) : (month = 12, day -= 18);
                break;
            case 3:
                (day < 21) ? (month = 12, day += 10) : (month = 1, day -= 20);
                break;
            case 4:
                (day < 21) ? (month = 1, day += 11) : (month = 2, day -= 20);
                break;
            case 5:
            case 6:
                (day < 22) ? (month -= 3, day += 10) : (month -= 2, day -= 21);
                break;
            case 7:
            case 8:
            case 9:
                (day < 23) ? (month -= 3, day += 9) : (month -= 2, day -= 22);
                break;
            case 10:
                (day < 23) ? (month = 7, day += 8) : (month = 8, day -= 22);
                break;
            case 11:
            case 12:
                (day < 22) ? (month -= 3, day += 9) : (month -= 2, day -= 21);
                break;
            default:
                break;
        }
    }
    if (format === null || format === undefined)
        return `${week[d]} ${month}/${day}`
    if (format === "y/m/d")
        return `${year}/${month}/${day}`;
    if (format === "d/m/y")
        return `${day}/${month}/${year}`;
}










//var grgSumOfDays = Array(Array(0, 31, 59, 90, 120, 151, 181, 212, 243, 273, 304, 334, 365), Array(0, 31, 60, 91, 121, 152, 182, 213, 244, 274, 305, 335, 366));
//var hshSumOfDays = Array(Array(0, 31, 62, 93, 124, 155, 186, 216, 246, 276, 306, 336, 365), Array(0, 31, 62, 93, 124, 155, 186, 216, 246, 276, 306, 336, 366));

//function ToShamsi(grgYear, grgMonth, grgDay, Format) {
//	var hshYear = grgYear - 621;
//	var hshMonth, hshDay;

//	var grgLeap = grgIsLeap(grgYear);
//	var hshLeap = hshIsLeap(hshYear - 1);

//	var hshElapsed;
//	var grgElapsed = grgSumOfDays[(grgLeap ? 1 : 0)][grgMonth - 1] + grgDay;

//	var XmasToNorooz = (hshLeap && grgLeap) ? 80 : 79;

//	if (grgElapsed <= XmasToNorooz) {
//		hshElapsed = grgElapsed + 286;
//		hshYear--;
//		if (hshLeap && !grgLeap)
//			hshElapsed++;
//	}
//	else {
//		hshElapsed = grgElapsed - XmasToNorooz;
//		hshLeap = hshIsLeap(hshYear);
//	}

//	for (var i = 1; i <= 12 ; i++) {
//		if (hshSumOfDays[(hshLeap ? 1 : 0)][i] >= hshElapsed) {
//			hshMonth = i;
//			hshDay = hshElapsed - hshSumOfDays[(hshLeap ? 1 : 0)][i - 1];
//			break;
//		}
//	}

//	if (Format == "Long")
//        return hshDayName(hshDayOfWeek(hshYear, hshMonth, hshDay)) + "  " + hshDay + " " + calNames("hf", hshMonth - 1) + " " + hshYear;
//    else if (Format == "Short")
//        return hshDayName(hshDayOfWeek(hshYear, hshMonth, hshDay)) + " " + hshDay + "/ " + hshMonth ;
//	else
//		return hshYear + " /" + hshMonth + " /" + hshDay;
//}


//function ToGregorian(hshYear, hshMonth, hshDay) {
//	var grgYear = hshYear + 621;
//	var grgMonth, grgDay;

//	var hshLeap = hshIsLeap(hshYear);
//	var grgLeap = grgIsLeap(grgYear);

//	var hshElapsed = hshSumOfDays[hshLeap ? 1 : 0][hshMonth - 1] + hshDay;
//	var grgElapsed;

//	if (hshMonth > 10 || (hshMonth == 10 && hshElapsed > 286 + (grgLeap ? 1 : 0))) {
//		grgElapsed = hshElapsed - (286 + (grgLeap ? 1 : 0));
//		grgLeap = grgIsLeap(++grgYear);
//	}
//	else {
//		hshLeap = hshIsLeap(hshYear - 1);
//		grgElapsed = hshElapsed + 79 + (hshLeap ? 1 : 0) - (grgIsLeap(grgYear - 1) ? 1 : 0);
//	}

//	for (var i = 1; i <= 12; i++) {
//		if (grgSumOfDays[grgLeap ? 1 : 0][i] >= grgElapsed) {
//			grgMonth = i;
//			grgDay = grgElapsed - grgSumOfDays[grgLeap ? 1 : 0][i - 1];
//			break;
//		}
//	}

//	return grgYear + "-" + grgMonth + "-" + grgDay;
//}

//function grgIsLeap(Year) {
//	return ((Year % 4) == 0 && ((Year % 100) != 0 || (Year % 400) == 0));
//}

//function hshIsLeap(Year) {
//	Year = (Year - 474) % 128;
//	Year = ((Year >= 30) ? 0 : 29) + Year;
//	Year = Year - Math.floor(Year / 33) - 1;
//	return ((Year % 4) == 0);
//}


//function hshDayOfWeek(hshYear, hshMonth, hshDay) {
//	var value;
//	value = hshYear - 1376 + hshSumOfDays[0][hshMonth - 1] + hshDay - 1;

//	for (var i = 1380; i < hshYear; i++)
//		if (hshIsLeap(i)) value++;
//	for (var i = hshYear; i < 1380; i++)
//		if (hshIsLeap(i)) value--;

//	value = value % 7;
//	if (value < 0) value = value + 7;

//	return (value);
//}

//function hshDayName(DayOfWeek) {
//	return calNames("df", DayOfWeek % 7);
//}

//function calNames(calendarName, monthNo) {
//	switch (calendarName) {
//		case "hf": return Array("فروردين", "ارديبهشت", "خرداد", "تير", "مرداد", "شهريور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند")[monthNo];
//		case "ge": return Array(" January ", " February ", " March ", " April ", " May ", " June ", " July ", " August ", " September ", " October ", " November ", " December ")[monthNo];
//		case "gf": return Array("ژانویه", "فوریه", "مارس", "آوریل", "مه", "ژوثن", "ژوییه", "اوت", "سپتامبر", "اكتبر", "نوامبر", "دسامبر")[monthNo];
//		case "df": return Array("شنبه", "یک‌شنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنج‌شنبه", "جمعه")[monthNo];
//		case "de": return Array("Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday")[monthNo];
//	}
//}
