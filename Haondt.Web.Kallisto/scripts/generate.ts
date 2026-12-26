import { COMPONENT_SPECS, RichText } from "@haondt/kallisto/spec";
import { parseArgs } from "node:util";
import { attributeValueToEnum, fail, kebabToPascalCase } from "./util";
import { stat } from "node:fs/promises";
import { mkdir } from "node:fs/promises";
import { join } from "node:path";
import nunjucks from "nunjucks";

const argValues = parseArgs({
    args: Bun.argv.slice(2),
    options: {
        out: { type: "string", short: "o" }
    }
}).values;

const outputDirectory = argValues.out;
if (!outputDirectory) fail(`Missing required option --out`);

const outputDirectoryStat = await stat(outputDirectory).catch(() => null);
if (!outputDirectoryStat) await mkdir(outputDirectory, { recursive: true });
if (outputDirectoryStat?.isFile()) fail(`Output directory "${outputDirectory}" is a file`);

const nunjucksEnvironment = nunjucks.configure(join(import.meta.dir, "templates"), {
    autoescape: false,
    trimBlocks: true,
    lstripBlocks: true,
    throwOnUndefined: true
});
nunjucksEnvironment.addFilter("pascal", kebabToPascalCase);
nunjucksEnvironment.addFilter("attributeEnumValue", attributeValueToEnum);
nunjucksEnvironment.addFilter("richText", (s: RichText) => {
    if (s.html)
        return s.html
            .replaceAll("<code>", "<c>")
            .replaceAll("</code>", "</c>");
    return s.text;
});

for (const [name, spec] of Object.entries(COMPONENT_SPECS)) {
    const lite = name.startsWith("lite-");
    const body = nunjucksEnvironment.render("component.cs.njk", { name, spec, lite });
    const className = `K${kebabToPascalCase(name)}`;
    const componentPath = join(outputDirectory, `${className}.cs`);
    console.log(`Creating component file for <${spec.tag}> at ${componentPath}`);
    await Bun.write(componentPath, body);
}

