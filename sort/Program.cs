

int[] bam = { 7, 3, 15, 27, 4, 0, 1, 13, 17, 8 };


bool end = true;
int shift = 1;
for (int i = 0; i < bam.Length; i++) {
    for (int j = 0; j < bam.Length - shift; j++) {
        if (bam[j] > bam[j + 1])
        {
            end = false;
            int temp = bam[j + 1];
            bam[j + 1] = bam[j];
            bam[j] = temp;
        }
    }
    if (end) {
        break;
    }
}

for (int i = 0; i < bam.Length; i++) { 
    Console.Write(bam[i] + " ");
}


// Для 9 задания
// добавлена ветвь