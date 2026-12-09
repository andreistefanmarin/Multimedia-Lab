const canvas = document.getElementById('gameCanvas');   
const ctx = canvas.getContext('2d');                    
const keypad = document.getElementById('keypad');       

const bpm = 160;                                         
const sixteenthSeconds = 60 / bpm / 4;                  
const stepsPerBar = 16;                                 
const visibleSteps = stepsPerBar * 2;                   
const stepHeight = canvas.height / visibleSteps;        

let notes = [];

const keyMap = {
    'Q': 60,
    '2': 61,
    'W': 62,
    '3': 63,
    'E': 64,
    'R': 65,
    '5': 66,
    'T': 67,
    '6': 68,
    'Y': 69,
    '7': 70,
    'U': 71,
    'I': 72
}

const canvasLeft = canvas.getBoundingClientRect().left;

for (const chord of data) {
    for (const chordNote of chord.keys) {
        const pianoKey = keypad.querySelector(`[data-key="${chordNote.key}"]`);
        if (!pianoKey) {
            throw new Error(`No keyboard key found for note "${chordNote.key}".`);
        }

        const keyBounds = pianoKey.getBoundingClientRect();
        notes.push({
            key: chordNote.key,
            duration: chordNote.duration,
            hand: chordNote.hand,
            step: chord.onBeat,
            x: keyBounds.left - canvasLeft,
            width: keyBounds.width,
            isBlack: pianoKey.classList.contains('blackKey')
        });
    }
}

const startTime = performance.now();

function drawNotes(elapsedSteps) {          
    ctx.clearRect(0, 0, canvas.width, canvas.height);                            
    
    for (const note of notes) {                                     
        const bottom = (elapsedSteps - note.step) * stepHeight;     
        const height = note.duration * stepHeight;                 
        const y = bottom - height;                                  
        if (bottom < 0 || y > canvas.height) {                      
            continue;                                               
        }

        ctx.fillStyle = note.hand === 'left'
            ? (note.isBlack ? '#1d4ed8' : '#3b82f6')
            : (note.isBlack ? '#c2410c' : '#f97316');
        ctx.beginPath(); 
        ctx.roundRect(note.x, y, note.width, height, 5); 
        ctx.fill(); 
        ctx.strokeStyle = '#172b4d'; 
        ctx.lineWidth = 1; 
        ctx.stroke(); 

        ctx.fillStyle = '#172b4d'; 
        ctx.font = '12px sans-serif'; 
        ctx.textAlign = 'center'; 
        ctx.textBaseline = 'bottom'; 
        ctx.fillText(note.key, note.x + note.width / 2, bottom - 4); 
    }
}

function render(now) {
    const elapsedSeconds = (now - startTime) / 1000;
    const elapsedSteps = elapsedSeconds / sixteenthSeconds;

    drawNotes(elapsedSteps);

    requestAnimationFrame(render);
}

requestAnimationFrame(render);

const pianoNotes = new Array(120).fill(null);
const oscillatorNodes = new Array(120).fill(null);

for(let midiCode = 60; midiCode < 72; midiCode++) {
    const div = keypad.querySelector(`[data-midi-code="${midiCode}"]`);
    const noteName = div.getAttribute('data-key');

    pianoNotes[midiCode] = new Audio(`notes/${noteName}.mp3`);
}

for(let midiCode = 60; midiCode < 72; midiCode++) {
    const audioContext = new AudioContext();
    const oscillator = audioContext.createOscillator();
    
    const frequency = Math.pow(2, (midiCode - 69) / 12) * 440;
    oscillator.type = 'sine'; //triangle, square, sawtooth
    oscillator.frequency.setValueAtTime(frequency, audioContext.currentTime);
    oscillator.connect(audioContext.destination);
    oscillatorNodes[midiCode] = oscillator; 
}

function playOscillator(midiCode) {
    
    oscillatorNodes[midiCode].start();
}

function stopOscillator(midiCode) {
    oscillatorNodes[midiCode].stop();
}

function playPianoNote(midiCode) {
    pianoNotes[midiCode].play();
}

function stopPianoNote(midiCode) {
    pianoNotes[midiCode].pause();
    pianoNotes[midiCode].position = 0;
}

document.addEventListener('keydown', function(e) {
    const pressedKey = e.key.toUpperCase();
    const midiCode = keyMap[pressedKey];    
    const div = keypad.querySelector(`[data-midi-code="${midiCode}"]`);
    div.classList.add('active');
    //playPianoNote(midiCode);
    playOscillator(midiCode);
})

document.addEventListener('keyup', function(e) {
    const pressedKey = e.key.toUpperCase();
    const midiCode = keyMap[pressedKey];
    const div = keypad.querySelector(`[data-midi-code="${midiCode}"]`);
    div.classList.remove('active');
    //stopPianoNote(midiCode);
    stopOscillator(midiCode);
})



