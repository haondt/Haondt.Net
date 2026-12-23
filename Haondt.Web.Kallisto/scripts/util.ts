export function fail(msg: string): never {
    console.error(msg);
    process.exit(1);
}

const KEBAB_CASE_BOUNDARY = /(?:^|-)-*(\w?)/g;

export function kebabToPascalCase(value: string) {
    return value.replace(KEBAB_CASE_BOUNDARY, (_, ch: string) => ch.toUpperCase());
}
