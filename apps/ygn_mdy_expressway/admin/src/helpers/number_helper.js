export const numberWithCommas = (x) => {
  if (x) return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

  return "0";
};

export const formatMoney = (amount) => {
  return `${numberWithCommas(amount)}`;
};

export const aggridformatMoney = (amount) => {
 
  return `${numberWithCommas(amount.value)}`;
};
