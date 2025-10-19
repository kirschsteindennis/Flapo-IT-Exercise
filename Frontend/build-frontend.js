const fs = require("fs-extra");
const path = require('path');

const sourceDir = path.join(__dirname, '../Backend/wwwroot/browser');
const targetDir = path.join(__dirname, '../Backend/wwwroot');

console.log('Source Directory: ', sourceDir);
console.log('Target Directory: ', targetDir);

if (!fs.existsSync(sourceDir)) {
  console.error('ERROR: Source directory does not exist: ', sourceDir);
  console.log('Available files in wwwroot:');
  if (fs.existsSync(path.join(__dirname, '../Backend/wwwroot'))) {
    const files = fs.readdirSync(path.join(__dirname, '../Backend/wwwroot'));
    console.log(files);
  } else {
    console.log('wwwroot directory does not exist');
  }
  process.exit(1);
}

try {
  const files = fs.readdirSync(sourceDir);

  console.log('Moving files:', files);

  files.forEach(file => {
    const sourceFile = path.join(sourceDir, file);
    const targetFile = path.join(targetDir, file);
    fs.moveSync(sourceFile, targetFile, { overwrite: true });
  });

  fs.removeSync(sourceDir);

  const itemsToRemove = [
    path.join(__dirname, '../Backend/wwwroot/prerendered-routes'),
    path.join(__dirname, '../Backend/wwwroot/3rdpartylicenses.txt')
  ];

  itemsToRemove.forEach(item => {
    if (fs.existsSync(item)) {
      fs.removeSync(item);
    }
  });

  console.log('Angular files reorganized successfully');
} catch (error) {
  console.error('Error during file reorganization:', error);
  process.exit(1);
}
