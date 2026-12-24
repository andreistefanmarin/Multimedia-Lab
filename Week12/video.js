const video = document.getElementById('sourceVideo');

const plain = document.getElementById('plain');
const plainContext = plain.getContext('2d');

const inverted = document.getElementById('inverted');
const invertedContext = inverted.getContext('2d');

const filter = document.getElementById('filter');
const filterContext = filter.getContext('2d');

const conv = document.getElementById('conv');
const convContext = conv.getContext('2d');

let w = video.width;
let h = video.height;

video.addEventListener('play', function() {
    resizeCanvas(plain);
    resizeCanvas(inverted);
    resizeCanvas(filter);
    resizeCanvas(conv);
    render();
});

function render()
{
    renderPlain();
    renderInverted();
    renderFilter();
    renderConv();
    requestAnimationFrame(render);
}

function renderPlain() 
{
    plainContext.drawImage(video, 0, 0);
}

function renderInverted() 
{
    const imageData = plainContext.getImageData(0, 0, w, h);
    for(let i=0; i < imageData.data.length; i += 4)
    {
        imageData.data[i] = 255 - imageData.data[i]; // Red channel
        imageData.data[i + 1] = 255 - imageData.data[i + 1]; // Green channel
        imageData.data[i + 2] = 255 - imageData.data[i + 2]; // Blue channel

    }
    invertedContext.putImageData(imageData, 0, 0);
}

function renderFilter()
{
    const imageData = plainContext.getImageData(0, 0, w, h);
    for(let i=0; i < imageData.data.length; i += 4)
    {
        const r = imageData.data[i];
        const g = imageData.data[i + 1];
        const b = imageData.data[i + 2];
        if(r < 30 && g > 190 && b < 50)
        {
            imageData.data[i+3] = 0; // Set alpha channel to 0 (transparent)
        }
    }
    filterContext.putImageData(imageData, 0, 0);
}

const kernel = [
    [-1, -1, -1],
    [-1, 8, -1],
    [-1, -1, -1]
]

function renderConv()
{
    const imageData = plainContext.getImageData(0, 0, w, h);
    let result = new Unit8ClampedArray(imageData.data.length);
    for(let row = 1; row < h - 1; row++)
    {
        for(let column = 1; column < w - 1; column++)
        {
            let sum = 0;
            for(let krow = -1; krow <= 1; krow++)
            {
                for(let kcolumn = -1; kcolumn <= 1; kcolumn++)
                {
                    const currentPixelIndex = ((row + krow) * w + (column + kcolumn)) * 4;
                    sum += imageData.data[currentPixelIndex] * kernel[krow + 1][kcolumn + 1];
                }
            }
            result[(row * w + column) * 4] = sum;
            result[(row * w + column) * 4 +1] = sum;
            result[(row * w + column) * 4 +2] = sum;
            result[(row * w + column) * 4 +3] = 255;
        }
    }
    const resultImageData = new ImageData(result, w, h);
    convContext.putImageData(resultImageData, 0, 0);
}

function resizeCanvas(canvas)
{
    canvas.width = w;
    canvas.height = h;
}


