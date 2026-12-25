import { Fragment, type ReactElement } from 'react';

export type Detail = { label: string; value: string };

export function DetailsList({ details }: { details: Detail[] }): ReactElement {
  return (
    <dl className="grid grid-cols-[max-content_1fr] gap-x-5 gap-y-1">
      {details.map(({ label, value }) => (
        <Fragment key={label}>
          <dt className="text-muted-foreground">{label}</dt>
          <dd className="break-words">{value}</dd>
        </Fragment>
      ))}
    </dl>
  );
}
