# Tailwind CSS

```sh
# init npm
npm init -y

# add tailwind
yarn add -D tailwindcss
```

`wwwroot/css/main.css`.

```css
@import "tailwindcss";

@source "../../**/*.cshtml";
@source "../../**/*.razor";
```

`Views/Shared/_Layout.cshtml`.

```cs
<link href="/css/main.css" rel="stylesheet">
```
