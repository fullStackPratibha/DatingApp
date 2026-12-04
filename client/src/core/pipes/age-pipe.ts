
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'age',
  standalone: true
})
export class AgePipe implements PipeTransform {

  transform(value: string | Date): number {
     console.log('Received DOB:', value);

    const today = new Date();
    const dob = new Date(value);

     console.log('Parsed DOB:', dob);
     console.log('DOB Year:', dob.getFullYear());

    let age = today.getFullYear() - dob.getFullYear();

    const monthDiff = today.getMonth() - dob.getMonth();

    if (
      monthDiff < 0 ||
      (monthDiff === 0 && today.getDate() < dob.getDate())
    ) {
      age--;
    }

    return age;
  }
}
