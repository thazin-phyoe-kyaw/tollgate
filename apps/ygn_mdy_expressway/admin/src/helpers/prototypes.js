Object.defineProperty(Object.prototype, "isNumber", {
  value: function () {
    return typeof this === "number" && !isNaN(this) && isFinite(this);
  },
});

Object.defineProperty(Number.prototype, "padStart", {
  value: function (length, padString = "0") {
    //console.log(this);
    if (this.isNumber()) {
      return this.toString().padStart(length, padString);
    }
    return "";
  },
});
