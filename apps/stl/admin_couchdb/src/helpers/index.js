/* eslint-disable no-prototype-builtins */
export const cloneObject = (obj) => {
  var clone = Array.isArray(obj) ? [] : {};
  for (var i in obj) {
    if (obj[i] != null && typeof obj[i] == "object") clone[i] = cloneObject(obj[i]);
    else clone[i] = obj[i];
  }
  return clone;
};

//https://stackoverflow.com/a/1349426/174316
export const makeId = (length) => {
  var result = "";
  var characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
  var charactersLength = characters.length;
  for (var i = 0; i < length; i++) {
    result += characters.charAt(Math.floor(Math.random() * charactersLength));
  }
  return result;
};

export const makeNumberId = (length) => {
  var result = "";
  var characters = "0123456789";
  var charactersLength = characters.length;
  for (var i = 0; i < length; i++) {
    result += characters.charAt(Math.floor(Math.random() * charactersLength));
  }
  return result;
};

export const convert2E164Format = (phoneNumber) => {
  if (phoneNumber.startsWith("+959")) {
    return phoneNumber;
  }

  if (phoneNumber.startsWith("09")) {
    return `+959${phoneNumber.substring(2)}`;
  }
  return null;
};

export const convert2E164Format2 = (countryCode, phoneNumber) => {
  if (countryCode == "95") {
    if (phoneNumber.startsWith("+959")) {
      phoneNumber = phoneNumber.substring(3);
    } else if (phoneNumber.startsWith("09")) {
      phoneNumber = phoneNumber.substring(1);
    }
  }

  return `+${countryCode}${phoneNumber}`;
};

export const convertE1642Normal = (e164Format) => {
  if (e164Format.startsWith("+959")) {
    return "09" + e164Format.substring(4);
  }

  return e164Format;
};

export const sleep = (ms) => {
  return new Promise((resolve) => setTimeout(resolve, ms));
};

export const sortArrayObj = (array = [], field, sort = "asc") => {
  const arr = [...array];
  const compare = (a, b) => {
    const va = a && a[field];
    const vb = b && b[field];
    if (va && vb) {
      if (sort === "desc" ? va < vb : va > vb) return 1;
      if (sort === "desc" ? vb < va : vb > va) return -1;
      return 0;
    }
    return 0;
  };
  arr.sort(compare);
  return arr;
};

export const numberWithCommas = (x) => {
  if (x) return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

  return "0";
};

export const compareObject = (source, target, idField) => {
  const fields = Object.keys(source);
  let id_same = false;
  let all_same = true;
  for (let index = 0; index < fields.length; index++) {
    const field = fields[index];
    if (source.hasOwnProperty(field)) {
      if (source[field] === target[field]) {
        if (field === idField) id_same = true;
      } else {
        all_same = false;
      }
    }
  }
  return all_same ? "SAME" : id_same ? "UPDATE" : "DIFF";
};

export const onlyInLeft = (left, right, compareFunction) => left.filter((leftValue) => !right.some((rightValue) => compareFunction(leftValue, rightValue)));
export const onlySame = (left, right, compareFunction) => left.filter((leftValue) => right.some((rightValue) => compareFunction(leftValue, rightValue)));

export const compare = (source, target, id) => {
  const resultObj = { SAME: [], UPDATE: [], DIFF: [] };
  for (let i = 0; i < source.length; i++) {
    const srcElement = source[i];
    for (let j = 0; j < target.length; j++) {
      const tgtElement = target[j];
      const result = compareObject(srcElement, tgtElement, id);
      resultObj[result].push(srcElement);
    }
  }
  return resultObj;
};

export const compareArray = (oldArray, newArray, comparer) => {
  const remove = onlyInLeft(oldArray, newArray, comparer);
  const add = onlyInLeft(newArray, oldArray, comparer);
  const same = onlySame(newArray, oldArray, comparer);
  return { add, remove, same };
};

export const matches = (obj, source) => Object.keys(source).every((key) => obj.hasOwnProperty(key) && obj[key] === source[key]);

// returns SAME, DIFF, UPDATE

export const compareArray2 = (oldArray, newArray, idField) => {
  const idComparer = (l, r) => l[idField] === r[idField];
  const remove = onlyInLeft(oldArray, newArray, idComparer);
  const add = onlyInLeft(newArray, oldArray, idComparer);
  const result = compare(newArray, oldArray, idField);

  return { add, remove, update: result.UPDATE, same: result.SAME };
};
