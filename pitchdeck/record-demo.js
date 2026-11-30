const { chromium } = require('playwright');
const fs = require('fs');

(async () => {
  const browser = await chromium.launch({
    headless: false,
    executablePath: 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
    args: ['--start-maximized']
  });

  const context = await browser.newContext({
    viewport: { width: 1280, height: 720 },
    recordVideo: { dir: './recording', size: { width: 1280, height: 720 } }
  });
  const page = await context.newPage();

  await page.setContent(`<!doctype html><html><body style="margin:0;background:#14532d;color:white;font-family:Arial;display:grid;place-items:center;height:100vh;text-align:center"><div><div style="font-size:74px">ग</div><h1 style="font-size:58px;margin:18px 0">Gram Sahayak</h1><p style="font-size:28px;color:#dff3dc">Your Voice. Your Rights. Your Government Services.</p></div></body></html>`);
  await page.waitForTimeout(3500);

  await page.goto('http://127.0.0.1:4200/', { waitUntil: 'networkidle' });
  await page.waitForTimeout(1800);

  await page.getByRole('button', { name: 'English' }).click();
  await page.waitForTimeout(700);

  await page.getByRole('button', { name: /Housing assistance/ }).click();
  await page.waitForTimeout(1800);

  const input = page.locator('input[name="message"]');
  await input.fill('Karnataka');
  await page.getByRole('button', { name: '➤' }).click();
  await page.waitForTimeout(1800);

  await input.fill('Udupi');
  await page.getByRole('button', { name: '➤' }).click();
  await page.waitForTimeout(1800);

  await input.fill('No');
  await page.getByRole('button', { name: '➤' }).click();
  await page.waitForTimeout(5000);

  await page.setContent(`<!doctype html><html><body style="margin:0;background:#edf5ee;color:#173126;font-family:Arial;display:grid;place-items:center;height:100vh;text-align:center"><div><h1 style="font-size:52px">One voice. One simple next step.</h1><p style="font-size:28px">Gram Sahayak — multilingual public-service guidance</p><p style="margin-top:40px;color:#66756d">Demo information is illustrative; confirm details with official sources.</p></div></body></html>`);
  await page.waitForTimeout(3500);

  await context.close();
  await browser.close();

  const files = fs.readdirSync('./recording').filter(f => f.endsWith('.webm'));
  if (!files.length) throw new Error('No browser recording was created');
  console.log('./recording/' + files[files.length - 1]);
})();
