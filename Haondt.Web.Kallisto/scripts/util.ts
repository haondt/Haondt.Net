export function fail(msg: string): never {
    console.error(msg);
    process.exit(1);
}

const KEBAB_CASE_BOUNDARY = /(?:^|-)-*(\w?)/g;

export function kebabToPascalCase(value: string) {
    return value.replace(KEBAB_CASE_BOUNDARY, (_, ch: string) => ch.toUpperCase());
}

export function numberToText(value: string) {
    return value
        .replace("0", "zero")
        .replace("1", "one")
        .replace("2", "two")
        .replace("3", "three")
        .replace("4", "four")
        .replace("5", "five")
        .replace("6", "six")
        .replace("7", "seven")
        .replace("8", "eight")
        .replace("9", "nine");
}

export function attributeValueToEnum(value: string) { return kebabToPascalCase(numberToText(value)); }
